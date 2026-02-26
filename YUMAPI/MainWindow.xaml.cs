using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using YUMAPI.ViewModels;

namespace YUMAPI
{
    // Déclaration de la fenêtre principale qui hérite de Window (WPF)
    public partial class MainWindow : Window
    {
        // Propriété privée qui simplifie l'accès au ViewModel
        // Permet d'éviter de caster DataContext à chaque utilisation
        private MainViewModel Vm => DataContext as MainViewModel;

        // Constructeur de la fenêtre
        public MainWindow()
        {
            // Initialise les composants définis dans le XAML
            InitializeComponent();

            // Associe un nouveau MainViewModel comme DataContext
            // Permet le binding entre la vue et le ViewModel (MVVM)
            DataContext = new MainViewModel();

            // Événement déclenché lorsque la fenêtre est complètement chargée
            Loaded += async (_, __) =>
            {
                // Vérifie que le ViewModel existe avant de l'utiliser
                if (Vm != null)
                    // Appelle la méthode d'initialisation asynchrone du ViewModel
                    await Vm.InitializeAsync();
            };
        }

        // Gestion de l'événement KeyDown sur la SearchBox
        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Vérifie si la touche pressée est "Entrée"
            // et si le ViewModel est disponible
            if (e.Key == Key.Enter && Vm != null)
            {
                // Exécute la commande de recherche définie dans le ViewModel
                Vm.SearchCommand.Execute(null);
            }
        }

        // Gestion du changement de sélection dans le sélecteur de langue
        private void LanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 🔐 Sécurité : évite le crash si DataContext pas prêt
            if (Vm == null)
                return;

            // Vérifie que l'objet émetteur est un ComboBox
            // et que l'élément sélectionné est un ComboBoxItem
            if (sender is ComboBox cb && cb.SelectedItem is ComboBoxItem item)
            {
                // Récupère la valeur du Tag de l'élément sélectionné
                // (probablement un code langue : "fr", "en", etc.)
                var tag = item.Tag?.ToString();

                // Vérifie que le Tag n'est ni null ni vide
                if (!string.IsNullOrWhiteSpace(tag))
                {
                    // Met à jour la langue sélectionnée dans le ViewModel
                    // Ce changement peut déclencher une mise à jour de l'UI via binding
                    Vm.SelectedLanguage = tag;
                }
            }
        }
    }
}