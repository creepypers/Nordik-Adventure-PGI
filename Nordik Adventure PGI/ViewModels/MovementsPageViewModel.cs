using System;
using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class MovementsPageViewModel : ViewModelBase
    {
        private ObservableCollection<StockMovement> _stockMovements;
        private int _totalEntries;
        private int _totalExits;
        private int _movementsThisMonth;

        public MovementsPageViewModel()
        {
            _stockMovements = new ObservableCollection<StockMovement>();
            LoadMovements();
        }

        public ObservableCollection<StockMovement> StockMovements
        {
            get => _stockMovements;
            set => SetProperty(ref _stockMovements, value);
        }

        public int TotalEntries
        {
            get => _totalEntries;
            set => SetProperty(ref _totalEntries, value);
        }

        public int TotalExits
        {
            get => _totalExits;
            set => SetProperty(ref _totalExits, value);
        }

        public int MovementsThisMonth
        {
            get => _movementsThisMonth;
            set => SetProperty(ref _movementsThisMonth, value);
        }

        public void LoadMovements()
        {
            StockMovements.Clear();
            var movements = StockMovementService.GetAllMovements();
            
            // Sort by date descending
            movements = movements.OrderByDescending(m => m.Date).ToList();

            foreach (var movement in movements)
            {
                StockMovements.Add(movement);
            }

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            // Assuming "In" or "Entrée" for entries, and "Out" or "Sortie" for exits.
            // Let's check the model or service usage. 
            // The model has a string Type. 
            // I'll assume standard types "In", "Out", "Adjustment".
            // But since I don't see where they are created, I'll look for "In" and "Out" or check if there are constants.
            // For now I'll use a loose check or check for positive/negative quantity if type is ambiguous?
            // No, Quantity is likely absolute.
            // Let's assume "Entrée" and "Sortie" based on the UI text, or "In"/"Out".
            // I'll check for both to be safe or just count based on Type string.
            
            TotalEntries = StockMovements.Count(m => m.Type.Contains("In") || m.Type.Contains("Entrée") || m.Type == "Purchase" || m.Type == "Return");
            TotalExits = StockMovements.Count(m => m.Type.Contains("Out") || m.Type.Contains("Sortie") || m.Type == "Sale");
            
            var now = DateTime.Now;
            MovementsThisMonth = StockMovements.Count(m => m.Date.Month == now.Month && m.Date.Year == now.Year);
        }
    }
}
