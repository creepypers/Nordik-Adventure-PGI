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

        private void LoadPurchaseOrders()
        {
            // TODO: Load from PurchaseOrderService when implemented
            // For now, create sample data
            PurchaseOrders.Clear();
        }

        public void ConfirmOrder(PurchaseOrder order)
        {
            order.Status = "Confirmée";
            // TODO: Update in service
        }
    }
}
