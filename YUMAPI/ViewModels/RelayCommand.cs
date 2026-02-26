using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace YUMAPI.ViewModels
{
    public sealed class RelayCommand : ICommand
    {
        // Action à exécuter lorsque la commande est déclenchée
        private readonly Action _execute;

        // Fonction optionnelle permettant de déterminer si la commande peut s'exécuter
        // (retourne true si exécutable, false sinon)
        private readonly Func<bool>? _canExecute;

        // Constructeur de la RelayCommand
        // - execute : méthode à appeler lors de l'exécution
        // - canExecute : condition d'autorisation d'exécution (optionnelle)
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        // Événement déclenché lorsque l'état d'exécution change
        // (permet à l'UI WPF d'activer/désactiver automatiquement les boutons liés)
        public event EventHandler? CanExecuteChanged;

        // Détermine si la commande peut s'exécuter
        // Si _canExecute est null, la commande est toujours exécutable (true par défaut)
        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        // Exécute l'action associée à la commande
        // Le paramètre n'est pas utilisé ici mais requis par l'interface ICommand
        public void Execute(object? parameter) => _execute();

        // Méthode permettant de notifier l'UI que l'état CanExecute a changé
        // (ex : pour rafraîchir l'état Enabled d’un bouton)
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
