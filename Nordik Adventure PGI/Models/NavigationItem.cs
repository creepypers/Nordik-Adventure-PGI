using System.ComponentModel;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Modèle pour les éléments de navigation du menu latéral
    /// </summary>
    public class NavigationItem : INotifyPropertyChanged
    {
        private bool _isSelected;

        /// <summary>
        /// Nom affiché de l'élément de navigation
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Icône de l'élément de navigation (emoji ou caractère)
        /// </summary>
        public string Icon { get; set; } = string.Empty;

        /// <summary>
        /// Identifiant unique de l'élément
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Indique si l'élément est actuellement sélectionné
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        /// <summary>
        /// Événement déclenché lors du changement d'une propriété
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Méthode pour déclencher l'événement PropertyChanged
        /// </summary>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}