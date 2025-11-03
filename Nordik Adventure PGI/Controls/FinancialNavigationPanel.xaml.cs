using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Controls
{
    public partial class FinancialNavigationPanel : UserControl
    {
        public static readonly DependencyProperty NavigationItemsProperty =
            DependencyProperty.Register(nameof(NavigationItems), typeof(ObservableCollection<NavigationItem>),
                typeof(FinancialNavigationPanel), new PropertyMetadata(null));

        public static readonly DependencyProperty SelectedNavigationItemProperty =
            DependencyProperty.Register(nameof(SelectedNavigationItem), typeof(NavigationItem),
                typeof(FinancialNavigationPanel), new PropertyMetadata(null, OnSelectedNavigationItemChanged));

        public ObservableCollection<NavigationItem> NavigationItems
        {
            get => (ObservableCollection<NavigationItem>)GetValue(NavigationItemsProperty);
            set => SetValue(NavigationItemsProperty, value);
        }

        public NavigationItem SelectedNavigationItem
        {
            get => (NavigationItem)GetValue(SelectedNavigationItemProperty);
            set => SetValue(SelectedNavigationItemProperty, value);
        }

        public delegate void NavigationChangedEventHandler(object sender, NavigationItem selectedItem);
        public event NavigationChangedEventHandler? NavigationChanged;

        public FinancialNavigationPanel()
        {
            InitializeComponent();
            InitializeNavigationItems();
        }

        private void InitializeNavigationItems()
        {
            NavigationItems = new ObservableCollection<NavigationItem>
            {
                new NavigationItem { Id = "Dashboard", Name = "Tableau de bord", Icon = "📊", IsSelected = true },
                new NavigationItem { Id = "SalesPage", Name = "Ventes", Icon = "💰" },
                new NavigationItem { Id = "CustomerOrdersPage", Name = "Commandes Clients", Icon = "📋" },
                new NavigationItem { Id = "InvoicesPage", Name = "Factures", Icon = "📄" },
                new NavigationItem { Id = "PaymentsPage", Name = "Paiements", Icon = "💳" },
                new NavigationItem { Id = "PaymentRecordingPage", Name = "Enregistrer Paiements", Icon = "💰" },
                new NavigationItem { Id = "PurchasesPage", Name = "Achats", Icon = "🛒" },
                new NavigationItem { Id = "ExpensesPage", Name = "Dépenses", Icon = "💸" },
                new NavigationItem { Id = "AccountingPage", Name = "Comptabilité", Icon = "📚" },
                new NavigationItem { Id = "TaxConfigurationPage", Name = "Configuration Taxes", Icon = "🏛️" },
                new NavigationItem { Id = "ReportsPage", Name = "Rapports", Icon = "📈" }
            };

            if (NavigationItems.Count > 0)
            {
                SelectedNavigationItem = NavigationItems[0];
            }
        }

        private static void OnSelectedNavigationItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FinancialNavigationPanel panel)
            {
                if (e.OldValue is NavigationItem oldItem)
                {
                    oldItem.IsSelected = false;
                }

                if (e.NewValue is NavigationItem newItem)
                {
                    newItem.IsSelected = true;
                    panel.NavigationChanged?.Invoke(panel, newItem);
                }
            }
        }

        private void NavigationListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0 && e.AddedItems[0] is NavigationItem selectedItem)
            {
                SelectedNavigationItem = selectedItem;
            }
        }
    }
}
