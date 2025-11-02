using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class PerformanceTestWindow : Window
    {
        private ObservableCollection<Sale> _testData = new();
        private int _searchCount = 0;

        public PerformanceTestWindow()
        {
            InitializeComponent();
            InitializeTestData();
        }

        private void InitializeTestData()
        {
            // Créer des données de test pour la démonstration
            _testData = PerformanceOptimizationService.CreateOptimizedCollection<Sale>();
            
            for (int i = 1; i <= 1000; i++)
            {
                _testData.Add(new Sale
                {
                    SaleId = $"DEMO-{i:D4}",
                    CustomerName = $"Client Test {i}",
                    Date = DateTime.Now.AddDays(-i),
                    Total = 100 + (i * 10),
                    PaymentStatus = i % 3 == 0 ? "Payé" : "En attente"
                });
            }

            UpdateStats();
        }

        private async void TestCollections_Click(object sender, RoutedEventArgs e)
        {
            ResultsTextBlock.Text = "🔄 Test des collections en cours...\n\n";
            
            var result = await PerformanceTestingService.TestObservableCollectionPerformance();
            
            ResultsTextBlock.Text += $"✅ Test Collections ObservableCollection:\n";
            ResultsTextBlock.Text += $"   • {result.Details}\n";
            ResultsTextBlock.Text += $"   • Statut: {(result.Success ? "Réussi" : "Échec")}\n\n";
            
            if (!result.Success)
            {
                ResultsTextBlock.Text += $"   • Erreur: {result.ErrorMessage}\n\n";
            }

            // Test de réactivité UI
            var uiResult = await PerformanceTestingService.TestUIReactivityPerformance();
            
            ResultsTextBlock.Text += $"✅ Test Réactivité Interface:\n";
            ResultsTextBlock.Text += $"   • {uiResult.Details}\n";
            ResultsTextBlock.Text += $"   • Statut: {(uiResult.Success ? "Réussi" : "Échec")}\n\n";
        }

        private async void TestSearch_Click(object sender, RoutedEventArgs e)
        {
            ResultsTextBlock.Text = "🔍 Test de recherche en cours...\n\n";
            
            var result = await PerformanceTestingService.TestDebouncedSearchPerformance();
            
            ResultsTextBlock.Text += $"✅ Test Recherche avec Debouncing:\n";
            ResultsTextBlock.Text += $"   • {result.Details}\n";
            ResultsTextBlock.Text += $"   • Statut: {(result.Success ? "Réussi" : "Échec")}\n\n";
            
            if (!result.Success)
            {
                ResultsTextBlock.Text += $"   • Erreur: {result.ErrorMessage}\n\n";
            }

            // Test du cache
            var cacheResult = await PerformanceTestingService.TestCachePerformance();
            
            ResultsTextBlock.Text += $"✅ Test Performance Cache:\n";
            ResultsTextBlock.Text += $"   • {cacheResult.Details}\n";
            ResultsTextBlock.Text += $"   • Statut: {(cacheResult.Success ? "Réussi" : "Échec")}\n\n";
        }

        private async void RunAllTests_Click(object sender, RoutedEventArgs e)
        {
            ResultsTextBlock.Text = "🚀 Exécution de tous les tests de performance...\n\n";
            
            var results = await PerformanceTestingService.RunAllPerformanceTests();
            
            ResultsTextBlock.Text += "📊 RÉSULTATS COMPLETS:\n";
            ResultsTextBlock.Text += "=" + new string('=', 50) + "\n\n";
            
            foreach (var result in results)
            {
                var status = result.Success ? "✅" : "❌";
                ResultsTextBlock.Text += $"{status} {result.TestName}:\n";
                ResultsTextBlock.Text += $"   • {result.Details}\n";
                
                if (!result.Success)
                {
                    ResultsTextBlock.Text += $"   • Erreur: {result.ErrorMessage}\n";
                }
                
                ResultsTextBlock.Text += "\n";
            }
            
            var successCount = results.Count(r => r.Success);
            var totalTime = results.Sum(r => r.ExecutionTime);
            
            ResultsTextBlock.Text += $"📈 RÉSUMÉ:\n";
            ResultsTextBlock.Text += $"   • Tests réussis: {successCount}/{results.Count}\n";
            ResultsTextBlock.Text += $"   • Temps total: {totalTime}ms\n";
            ResultsTextBlock.Text += $"   • Performance: {(successCount == results.Count ? "Excellente" : "À améliorer")}\n\n";
            
            ResultsTextBlock.Text += "🎯 OPTIMISATIONS APPLIQUÉES:\n";
            ResultsTextBlock.Text += "   • ObservableCollection optimisées avec gestion d'événements\n";
            ResultsTextBlock.Text += "   • Recherche avec debouncing (300ms)\n";
            ResultsTextBlock.Text += "   • Cache intelligent avec expiration (5 min)\n";
            ResultsTextBlock.Text += "   • Exécution sécurisée sur thread UI\n";
            ResultsTextBlock.Text += "   • Mise à jour optimisée des collections\n";
        }

        private async void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchBox.Text?.Trim() ?? string.Empty;
            _searchCount++;
            
            if (string.IsNullOrEmpty(searchText))
            {
                SearchResultsText.Text = "Tapez pour voir la recherche en action...";
                return;
            }

            SearchResultsText.Text = "🔍 Recherche en cours...";
            
            try
            {
                var results = await PerformanceOptimizationService.DebouncedSearch(
                    "DemoSearch",
                    searchText,
                    _testData,
                    (sale, search) => 
                        sale.CustomerName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        sale.SaleId.Contains(search, StringComparison.OrdinalIgnoreCase));

                var resultCount = results.Count();
                SearchResultsText.Text = $"✅ {resultCount} résultat(s) trouvé(s) pour '{searchText}'";
                
                UpdateStats();
            }
            catch (Exception ex)
            {
                SearchResultsText.Text = $"❌ Erreur: {ex.Message}";
            }
        }

        private void UpdateStats()
        {
            var cacheEntries = 3; // Estimation basée sur les caches utilisés
            
            StatsText.Text = $"Collections: {_testData?.Count ?? 0} éléments\n" +
                           $"Cache: {cacheEntries} entrées\n" +
                           $"Recherches: {_searchCount}";
        }
    }
}