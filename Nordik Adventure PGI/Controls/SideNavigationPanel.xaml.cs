using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Controls
{
    /// <summary>
    /// Logique d'interaction pour SideNavigationPanel.xaml
    /// Menu latéral de navigation avec style blob
    /// </summary>
    public partial class SideNavigationPanel : UserControl
    {
        public SideNavigationPanel()
        {
            InitializeComponent();
            InitializeNavigationItems();
        }

        /// <summary>
        /// Propriété de dépendance pour la collection des éléments de navigation
        /// </summary>
        public static readonly DependencyProperty NavigationItemsProperty =
            DependencyProperty.Register(
                nameof(NavigationItems),
                typeof(ObservableCollection<NavigationItem>),
                typeof(SideNavigationPanel),
                new PropertyMetadata(null));

        /// <summary>
        /// Collection des éléments de navigation
        /// </summary>
        public ObservableCollection<NavigationItem> NavigationItems
        {
            get => (ObservableCollection<NavigationItem>)GetValue(NavigationItemsProperty);
            set => SetValue(NavigationItemsProperty, value);
        }

        /// <summary>
        /// Propriété de dépendance pour le titre du panneau
        /// </summary>
        public static readonly DependencyProperty PanelTitleProperty =
            DependencyProperty.Register(
                nameof(PanelTitle),
                typeof(string),
                typeof(SideNavigationPanel),
                new PropertyMetadata("Gestion des Stocks"));

        /// <summary>
        /// Titre du panneau de navigation
        /// </summary>
        public string PanelTitle
        {
            get => (string)GetValue(PanelTitleProperty);
            set => SetValue(PanelTitleProperty, value);
        }

        /// <summary>
        /// Propriété de dépendance pour l'élément de navigation sélectionné
        /// </summary>
        public static readonly DependencyProperty SelectedNavigationItemProperty =
            DependencyProperty.Register(
                nameof(SelectedNavigationItem),
                typeof(NavigationItem),
                typeof(SideNavigationPanel),
                new PropertyMetadata(null, OnSelectedNavigationItemChanged));

        /// <summary>
        /// Élément de navigation actuellement sélectionné
        /// </summary>
        public NavigationItem? SelectedNavigationItem
        {
            get => (NavigationItem?)GetValue(SelectedNavigationItemProperty);
            set => SetValue(SelectedNavigationItemProperty, value);
        }

        /// <summary>
        /// Événement déclenché lors du changement de sélection
        /// </summary>
        public static readonly RoutedEvent NavigationChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(NavigationChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(SideNavigationPanel));

        /// <summary>
        /// Événement public pour le changement de navigation
        /// </summary>
        public event RoutedEventHandler NavigationChanged
        {
            add => AddHandler(NavigationChangedEvent, value);
            remove => RemoveHandler(NavigationChangedEvent, value);
        }

        /// <summary>
        /// Initialise les éléments de navigation par défaut
        /// </summary>
        private void InitializeNavigationItems()
        {
            NavigationItems = new ObservableCollection<NavigationItem>
            {
                new NavigationItem { Id = "products", Name = "Produits", Icon = "📦", IsSelected = true },
                new NavigationItem { Id = "categories", Name = "Catégories", Icon = "📂" },
                new NavigationItem { Id = "suppliers", Name = "Fournisseurs", Icon = "🏢" },
                new NavigationItem { Id = "purchases", Name = "Achats", Icon = "🛒" },
                new NavigationItem { Id = "restocking", Name = "Réapprovisionnement", Icon = "📈" },
                new NavigationItem { Id = "movements", Name = "Mouvements", Icon = "🔄" },
            };

            // Sélectionner le premier élément par défaut
            if (NavigationItems.Count > 0)
            {
                SelectedNavigationItem = NavigationItems[0];
            }
        }

        /// <summary>
        /// Gestionnaire du changement d'élément sélectionné
        /// </summary>
        private static void OnSelectedNavigationItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SideNavigationPanel panel)
            {
                // Mettre à jour l'état IsSelected des éléments
                if (panel.NavigationItems != null)
                {
                    foreach (var item in panel.NavigationItems)
                    {
                        item.IsSelected = item == e.NewValue;
                    }
                }

                // Déclencher l'événement de changement de navigation
                var args = new RoutedEventArgs(NavigationChangedEvent);
                panel.RaiseEvent(args);
            }
        }

        /// <summary>
        /// Sélectionne un élément de navigation par son ID
        /// </summary>
        /// <param name="navigationId">ID de l'élément à sélectionner</param>
        public void SelectNavigation(string navigationId)
        {
            if (NavigationItems != null)
            {
                var item = NavigationItems.FirstOrDefault(x => x.Id == navigationId);
                if (item != null)
                {
                    SelectedNavigationItem = item;
                }
            }
        }

        /// <summary>
        /// Obtient l'ID de l'élément actuellement sélectionné
        /// </summary>
        /// <returns>ID de l'élément sélectionné ou null</returns>
        public string? GetSelectedNavigationId()
        {
            return SelectedNavigationItem?.Id;
        }
    }
}