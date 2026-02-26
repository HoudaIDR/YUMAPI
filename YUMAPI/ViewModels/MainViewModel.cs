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
    // ViewModel principal de l'application
    // Implémente INotifyPropertyChanged pour permettre le binding dynamique avec l'UI (MVVM)
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        // Client pour interagir avec l'API TheMealDB
        private readonly MealDbClient _mealDb = new();

        // Client responsable de la traduction des textes
        private readonly TranslationClient _translator = new();

        // Cache en mémoire : (mealId, langue) => détail déjà traduit
        // Permet d'éviter de refaire des appels API + traductions inutiles
        private readonly Dictionary<(string id, string lang), RecipeDetail> _detailCache = new();

        // Liste observable des recettes affichées (mise à jour automatique de l’UI)
        public ObservableCollection<MealListItem> Meals { get; } = new();

        // Recette actuellement sélectionnée dans la liste
        private MealListItem? _selectedMeal;
        public MealListItem? SelectedMeal
        {
            get => _selectedMeal;
            set
            {
                if (_selectedMeal == value) return; // évite les rechargements inutiles
                _selectedMeal = value;
                OnPropertyChanged();

                // Charge automatiquement le détail quand on sélectionne une recette
                _ = LoadSelectedMealDetailAsync();
            }
        }

        // Détail complet de la recette sélectionnée
        private RecipeDetail? _detail;
        public RecipeDetail? Detail
        {
            get => _detail;
            set { _detail = value; OnPropertyChanged(); }
        }

        // Indique si une opération (recherche, chargement, traduction) est en cours
        // Permet d’afficher un loader dans l’interface
        private bool _isLoading = true;
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        // Texte saisi dans la barre de recherche
        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        // Langue actuellement sélectionnée (par défaut : anglais)
        private string _selectedLanguage = "en"; // default
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage == value) return; // évite retraduction inutile
                _selectedLanguage = value;
                OnPropertyChanged();

                // Recharge la recette sélectionnée dans la nouvelle langue
                _ = RefreshTranslationAsync();
            }
        }

        // Commande liée au bouton de recherche (pattern MVVM)
        public ICommand SearchCommand { get; }

        // Constructeur
        public MainViewModel()
        {
            // Associe la commande à la méthode SearchAsync
            SearchCommand = new RelayCommand(() => _ = SearchAsync());
        }

        // Méthode appelée au démarrage de l'application
        public async Task InitializeAsync()
        {
            IsLoading = true;
            try
            {
                // Démarre avec une recherche par défaut
                await FillMealsAsync("chicken");
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Lance une recherche basée sur le texte saisi
        public async Task SearchAsync()
        {
            var q = (SearchText ?? "").Trim();

            // Si champ vide → recherche par défaut
            if (string.IsNullOrWhiteSpace(q)) q = "chicken";

            IsLoading = true;
            Detail = null; // reset du détail actuel

            try
            {
                await FillMealsAsync(q);
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Remplit la collection Meals à partir d'une requête
        private async Task FillMealsAsync(string query)
        {
            Meals.Clear();

            // Appel API
            var results = await _mealDb.SearchByNameAsync(query);

            // Filtre + tri alphabétique
            foreach (var m in results
                         .Where(x => !string.IsNullOrWhiteSpace(x.idMeal))
                         .OrderBy(x => x.strMeal))
            {
                // Mapping DTO → modèle UI
                Meals.Add(RecipeMapper.ToListItem(m));
            }

            // Sélectionne automatiquement le premier résultat
            SelectedMeal = Meals.FirstOrDefault();
        }

        // Charge le détail complet de la recette sélectionnée
        private async Task LoadSelectedMealDetailAsync()
        {
            if (SelectedMeal == null) return;

            IsLoading = true;
            try
            {
                var id = SelectedMeal.Id;
                var lang = SelectedLanguage;

                // Vérifie si déjà en cache (évite API + traduction)
                if (_detailCache.TryGetValue((id, lang), out var cached))
                {
                    Detail = cached;
                    return;
                }

                // Appel API pour obtenir le détail brut
                var dto = await _mealDb.LookupByIdAsync(id);
                if (dto == null) return;

                var baseDetail = RecipeMapper.ToDetail(dto);

                // Traduction uniquement si langue ≠ anglais
                if (lang != "en")
                {
                    baseDetail.Title =
                        await _translator.TranslateAsync(baseDetail.Title, "en", lang);

                    baseDetail.Instructions =
                        await _translator.TranslateAsync(baseDetail.Instructions, "en", lang);

                    // Traduction des ingrédients ligne par ligne
                    var translatedIngs = new ObservableCollection<string>();
                    foreach (var ing in baseDetail.Ingredients)
                        translatedIngs.Add(
                            await _translator.TranslateAsync(ing, "en", lang));

                    baseDetail.Ingredients = translatedIngs;

                    // Traduction catégorie et origine si présentes
                    if (!string.IsNullOrWhiteSpace(baseDetail.Category))
                        baseDetail.Category =
                            await _translator.TranslateAsync(baseDetail.Category!, "en", lang);

                    if (!string.IsNullOrWhiteSpace(baseDetail.Area))
                        baseDetail.Area =
                            await _translator.TranslateAsync(baseDetail.Area!, "en", lang);
                }

                // Stockage dans le cache
                _detailCache[(id, lang)] = baseDetail;

                // Mise à jour UI
                Detail = baseDetail;
            }
            catch (Exception ex)
            {
                // Gestion simple des erreurs avec popup
                MessageBox.Show(
                    $"Erreur: {ex.Message}",
                    "Yum!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Recharge la recette actuelle dans la nouvelle langue sélectionnée
        private async Task RefreshTranslationAsync()
        {
            if (SelectedMeal != null)
                await LoadSelectedMealDetailAsync();
        }

        // Événement nécessaire pour notifier l’UI des changements de propriétés
        public event PropertyChangedEventHandler? PropertyChanged;

        // Méthode utilitaire pour déclencher PropertyChanged automatiquement
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
