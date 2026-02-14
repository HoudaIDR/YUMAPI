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
    public partial class MainWindow : Window
    {
        private MainViewModel Vm => DataContext as MainViewModel;

        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();

            Loaded += async (_, __) =>
            {
                if (Vm != null)
                    await Vm.InitializeAsync();
            };
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Vm != null)
            {
                Vm.SearchCommand.Execute(null);
            }
        }

        private void LanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 🔐 Sécurité : évite le crash si DataContext pas prêt
            if (Vm == null)
                return;

            if (sender is ComboBox cb && cb.SelectedItem is ComboBoxItem item)
            {
                var tag = item.Tag?.ToString();

                if (!string.IsNullOrWhiteSpace(tag))
                {
                    Vm.SelectedLanguage = tag;
                }
            }
        }
    }
}