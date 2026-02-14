using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using YUMAPI.Models;
using YUMAPI.Services;

namespace YUMAPI.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private readonly MealDbClient _mealDb = new();
        private readonly TranslationClient _translator = new();

        // Cache: (mealId, lang) => translated detail
        private readonly Dictionary<(string id, string lang), RecipeDetail> _detailCache = new();

        public ObservableCollection<MealListItem> Meals { get; } = new();

        private MealListItem? _selectedMeal;
        public MealListItem? SelectedMeal
        {
            get => _selectedMeal;
            set
            {
                if (_selectedMeal == value) return;
                _selectedMeal = value;
                OnPropertyChanged();
                _ = LoadSelectedMealDetailAsync();
            }
        }

        private RecipeDetail? _detail;
        public RecipeDetail? Detail
        {
            get => _detail;
            set { _detail = value; OnPropertyChanged(); }
        }

        private bool _isLoading = true;
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        private string _selectedLanguage = "en"; // default
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage == value) return;
                _selectedLanguage = value;
                OnPropertyChanged();
                _ = RefreshTranslationAsync();
            }
        }

        public ICommand SearchCommand { get; }

        public MainViewModel()
        {
            SearchCommand = new RelayCommand(() => _ = SearchAsync());
        }

        public async Task InitializeAsync()
        {
            IsLoading = true;
            try
            {
                // démarre avec une recherche par défaut (ex: chicken)
                await FillMealsAsync("chicken");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task SearchAsync()
        {
            var q = (SearchText ?? "").Trim();
            if (string.IsNullOrWhiteSpace(q)) q = "chicken";

            IsLoading = true;
            Detail = null;

            try
            {
                await FillMealsAsync(q);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task FillMealsAsync(string query)
        {
            Meals.Clear();

            var results = await _mealDb.SearchByNameAsync(query);
            foreach (var m in results
                         .Where(x => !string.IsNullOrWhiteSpace(x.idMeal))
                         .OrderBy(x => x.strMeal))
            {
                Meals.Add(RecipeMapper.ToListItem(m));
            }

            SelectedMeal = Meals.FirstOrDefault();
        }

        private async Task LoadSelectedMealDetailAsync()
        {
            if (SelectedMeal == null) return;

            IsLoading = true;
            try
            {
                var id = SelectedMeal.Id;
                var lang = SelectedLanguage;

                if (_detailCache.TryGetValue((id, lang), out var cached))
                {
                    Detail = cached;
                    return;
                }

                var dto = await _mealDb.LookupByIdAsync(id);
                if (dto == null) return;

                var baseDetail = RecipeMapper.ToDetail(dto);

                // Translate only if not English
                if (lang != "en")
                {
                    baseDetail.Title = await _translator.TranslateAsync(baseDetail.Title, "en", lang);
                    baseDetail.Instructions = await _translator.TranslateAsync(baseDetail.Instructions, "en", lang);

                    // ingrédients : on traduit chaque ligne (simple)
                    var translatedIngs = new ObservableCollection<string>();
                    foreach (var ing in baseDetail.Ingredients)
                        translatedIngs.Add(await _translator.TranslateAsync(ing, "en", lang));
                    baseDetail.Ingredients = translatedIngs;

                    // category/area
                    if (!string.IsNullOrWhiteSpace(baseDetail.Category))
                        baseDetail.Category = await _translator.TranslateAsync(baseDetail.Category!, "en", lang);
                    if (!string.IsNullOrWhiteSpace(baseDetail.Area))
                        baseDetail.Area = await _translator.TranslateAsync(baseDetail.Area!, "en", lang);
                }

                _detailCache[(id, lang)] = baseDetail;
                Detail = baseDetail;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Yum!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RefreshTranslationAsync()
        {
            // Si on a déjà une recette sélectionnée, on recharge la detail dans la nouvelle langue
            if (SelectedMeal != null)
                await LoadSelectedMealDetailAsync();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
