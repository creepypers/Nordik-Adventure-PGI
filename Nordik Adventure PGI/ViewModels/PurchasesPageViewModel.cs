using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel pour la page des achats/commandes fournisseurs
    /// </summary>
    public class PurchasesPageViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Models.PurchaseOrder> _purchaseOrders;
        private int _pendingOrdersCount;
        private int _confirmedOrdersCount;
        private decimal _totalPendingAmount;
        private DateTime _lastOrderDate;

        public PurchasesPageViewModel()
        {
            _purchaseOrders = new ObservableCollection<Models.PurchaseOrder>();
            LoadPurchaseOrders();
        }

        /// <summary>
        /// Collection des commandes d'achat
        /// </summary>
        public ObservableCollection<Models.PurchaseOrder> PurchaseOrders
        {
            get => _purchaseOrders;
            set => SetProperty(ref _purchaseOrders, value);
        }

        /// <summary>
        /// Nombre de commandes en attente
        /// </summary>
        public int PendingOrdersCount
        {
            get => _pendingOrdersCount;
            set => SetProperty(ref _pendingOrdersCount, value);
        }

        /// <summary>
        /// Nombre de commandes confirmées
        /// </summary>
        public int ConfirmedOrdersCount
        {
            get => _confirmedOrdersCount;
            set => SetProperty(ref _confirmedOrdersCount, value);
        }

        /// <summary>
        /// Montant total des commandes en attente
        /// </summary>
        public decimal TotalPendingAmount
        {
            get => _totalPendingAmount;
            set => SetProperty(ref _totalPendingAmount, value);
        }

        /// <summary>
        /// Date de la dernière commande
        /// </summary>
        public DateTime LastOrderDate
        {
            get => _lastOrderDate;
            set => SetProperty(ref _lastOrderDate, value);
        }

        /// <summary>
        /// Charge les commandes d'achat
        /// </summary>
        private void LoadPurchaseOrders()
        {
            try
            {
                // Pour l'instant, créer des données d'exemple
                // TODO: Remplacer par un service réel de gestion des commandes d'achat
                var sampleOrders = new[]
                {
                    new Models.PurchaseOrder
                    {
                        OrderId = "PO-2025-001",
                        SupplierName = "Équipements Nordiques Inc.",
                        OrderDate = DateTime.Now.AddDays(-5),
                        ExpectedDeliveryDate = DateTime.Now.AddDays(10),
                        Status = "En attente",
                        Total = 2450.75m,
                        Items = new System.Collections.Generic.List<PurchaseOrderItem>
                        {
                            new PurchaseOrderItem { ProductSku = "TENT-001", ProductName = "Tente 4 saisons", Quantity = 5, UnitCost = 299.99m },
                            new PurchaseOrderItem { ProductSku = "SLEEP-001", ProductName = "Sac de couchage -20°C", Quantity = 10, UnitCost = 149.99m }
                        }
                    },
                    new Models.PurchaseOrder
                    {
                        OrderId = "PO-2025-002",
                        SupplierName = "Aventure Plein Air Ltée",
                        OrderDate = DateTime.Now.AddDays(-3),
                        ExpectedDeliveryDate = DateTime.Now.AddDays(7),
                        Status = "En attente",
                        Total = 1875.50m,
                        Items = new System.Collections.Generic.List<PurchaseOrderItem>
                        {
                            new PurchaseOrderItem { ProductSku = "BOOT-001", ProductName = "Bottes de randonnée", Quantity = 8, UnitCost = 199.99m },
                            new PurchaseOrderItem { ProductSku = "PACK-001", ProductName = "Sac à dos 65L", Quantity = 6, UnitCost = 89.99m }
                        }
                    },
                    new Models.PurchaseOrder
                    {
                        OrderId = "PO-2025-003",
                        SupplierName = "Équipements Nordiques Inc.",
                        OrderDate = DateTime.Now.AddDays(-1),
                        ExpectedDeliveryDate = DateTime.Now.AddDays(14),
                        Status = "Confirmée",
                        Total = 3200.00m,
                        Items = new System.Collections.Generic.List<PurchaseOrderItem>
                        {
                            new PurchaseOrderItem { ProductSku = "ROPE-001", ProductName = "Corde d'escalade 60m", Quantity = 12, UnitCost = 125.00m },
                            new PurchaseOrderItem { ProductSku = "HELM-001", ProductName = "Casque d'escalade", Quantity = 15, UnitCost = 75.00m }
                        }
                    }
                };

                PurchaseOrders.Clear();
                foreach (var order in sampleOrders.OrderByDescending(o => o.OrderDate))
                {
                    PurchaseOrders.Add(order);
                }

                // Calculer les métriques
                UpdateMetrics();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("PurchasesPageViewModel", "LoadPurchaseOrders", 
                    "Erreur lors du chargement des commandes d'achat", ex);
            }
        }

        /// <summary>
        /// Met à jour les métriques affichées
        /// </summary>
        private void UpdateMetrics()
        {
            PendingOrdersCount = PurchaseOrders.Count(o => o.Status == "En attente");
            ConfirmedOrdersCount = PurchaseOrders.Count(o => o.Status == "Confirmée");
            TotalPendingAmount = PurchaseOrders.Where(o => o.Status == "En attente").Sum(o => o.Total);
            LastOrderDate = PurchaseOrders.Any() ? PurchaseOrders.Max(o => o.OrderDate) : DateTime.Now;
        }

        /// <summary>
        /// Confirme une commande d'achat
        /// </summary>
        public void ConfirmOrder(Models.PurchaseOrder order)
        {
            if (order != null && order.Status == "En attente")
            {
                order.Status = "Confirmée";
                UpdateMetrics();
                
                ServiceLogger.LogInfo("PurchasesPageViewModel", "ConfirmOrder", 
                    $"Commande {order.OrderId} confirmée");
            }
        }

        /// <summary>
        /// Actualise les données
        /// </summary>
        public void RefreshData()
        {
            LoadPurchaseOrders();
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        #endregion
    }
}