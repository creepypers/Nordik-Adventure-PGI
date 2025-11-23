using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Purchases Page
    /// </summary>
    public class PurchasesPageViewModel : ViewModelBase
    {
        private ObservableCollection<PurchaseOrder> _purchaseOrders;
        private int _pendingOrdersCount;
        private int _confirmedOrdersCount;
        private decimal _totalPendingAmount;

        public PurchasesPageViewModel()
        {
            _purchaseOrders = new ObservableCollection<PurchaseOrder>();
            LoadPurchaseOrders();
        }

        public ObservableCollection<PurchaseOrder> PurchaseOrders
        {
            get => _purchaseOrders;
            set => SetProperty(ref _purchaseOrders, value);
        }

        public int PendingOrdersCount
        {
            get => _pendingOrdersCount;
            set => SetProperty(ref _pendingOrdersCount, value);
        }

        public int ConfirmedOrdersCount
        {
            get => _confirmedOrdersCount;
            set => SetProperty(ref _confirmedOrdersCount, value);
        }

        public decimal TotalPendingAmount
        {
            get => _totalPendingAmount;
            set => SetProperty(ref _totalPendingAmount, value);
        }

        private void LoadPurchaseOrders()
        {
            PurchaseOrders.Clear();
            var orders = PurchaseOrderService.GetAllPurchaseOrders();
            
            // Sort by date descending
            orders = orders.OrderByDescending(o => o.OrderDate).ToList();

            foreach (var order in orders)
            {
                PurchaseOrders.Add(order);
            }

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            PendingOrdersCount = PurchaseOrders.Count(o => o.Status == "En attente");
            ConfirmedOrdersCount = PurchaseOrders.Count(o => o.Status == "Confirmée" || o.Status == "Livrée");
            TotalPendingAmount = PurchaseOrders.Where(o => o.Status == "En attente").Sum(o => o.Total);
        }

        public void ConfirmOrder(PurchaseOrder order)
        {
            order.Status = "Confirmée";
            PurchaseOrderService.UpdatePurchaseOrder(order);
            UpdateStatistics();
        }
    }
}
