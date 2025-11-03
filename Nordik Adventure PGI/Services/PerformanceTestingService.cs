using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour tester et valider les optimisations de performance
    /// </summary>
    public static class PerformanceTestingService
    {
        /// <summary>
        /// Teste les performances des collections ObservableCollection
        /// </summary>
        public static async Task<PerformanceTestResult> TestObservableCollectionPerformance()
        {
            var result = new PerformanceTestResult { TestName = "ObservableCollection Performance" };
            var stopwatch = new Stopwatch();

            try
            {
                // Test 1: Création et ajout d'éléments
                stopwatch.Start();
                var collection = PerformanceOptimizationService.CreateOptimizedCollection<Sale>();
                
                // Simuler l'ajout de 1000 ventes
                for (int i = 0; i < 1000; i++)
                {
                    collection.Add(new Sale
                    {
                        SaleId = $"SALE-{i:D4}",
                        CustomerName = $"Client {i}",
                        Date = DateTime.Now.AddDays(-i),
                        Total = 100 + i,
                        PaymentStatus = i % 2 == 0 ? "Payé" : "En attente"
                    });
                }
                stopwatch.Stop();
                
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
                result.ItemsProcessed = collection.Count;
                result.Success = true;
                result.Details = $"Ajout de {collection.Count} éléments en {stopwatch.ElapsedMilliseconds}ms";
                
                System.Diagnostics.Debug.WriteLine($"Performance Test - ObservableCollection: {result.Details}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Teste les performances de la recherche avec debouncing
        /// </summary>
        public static async Task<PerformanceTestResult> TestDebouncedSearchPerformance()
        {
            var result = new PerformanceTestResult { TestName = "Debounced Search Performance" };
            var stopwatch = new Stopwatch();

            try
            {
                // Créer un jeu de données de test
                var testData = Enumerable.Range(1, 10000).Select(i => new Sale
                {
                    SaleId = $"SALE-{i:D5}",
                    CustomerName = $"Client {i}",
                    Date = DateTime.Now.AddDays(-i),
                    Total = 100 + i,
                    PaymentStatus = i % 3 == 0 ? "Payé" : "En attente"
                }).ToList();

                stopwatch.Start();
                
                // Effectuer plusieurs recherches simultanées (simulation de frappe rapide)
                var searchTasks = new List<Task<IEnumerable<Sale>>>();
                
                for (int i = 0; i < 10; i++)
                {
                    var searchText = $"Client {i * 100}";
                    var task = PerformanceOptimizationService.DebouncedSearch(
                        $"TestSearch_{i}",
                        searchText,
                        testData,
                        (sale, search) => sale.CustomerName.Contains(search, StringComparison.OrdinalIgnoreCase));
                    
                    searchTasks.Add(task);
                }

                var results = await Task.WhenAll(searchTasks);
                stopwatch.Stop();

                var totalResults = results.Sum(r => r.Count());
                
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
                result.ItemsProcessed = totalResults;
                result.Success = true;
                result.Details = $"10 recherches simultanées sur {testData.Count} éléments, {totalResults} résultats trouvés en {stopwatch.ElapsedMilliseconds}ms";
                
                System.Diagnostics.Debug.WriteLine($"Performance Test - Debounced Search: {result.Details}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Teste les performances du cache
        /// </summary>
        public static async Task<PerformanceTestResult> TestCachePerformance()
        {
            var result = new PerformanceTestResult { TestName = "Cache Performance" };
            var stopwatch = new Stopwatch();

            try
            {
                // Vider le cache pour commencer proprement
                PerformanceOptimizationService.CacheManager.InvalidateCache();

                // Test 1: Premier accès (pas de cache)
                stopwatch.Start();
                var data1 = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "TestData",
                    () => {
                        // Simuler une opération coûteuse
                        System.Threading.Thread.Sleep(100);
                        return Enumerable.Range(1, 1000).Select(i => $"Item {i}").ToList();
                    });
                var firstAccessTime = stopwatch.ElapsedMilliseconds;
                stopwatch.Restart();

                // Test 2: Deuxième accès (avec cache)
                var data2 = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "TestData",
                    () => {
                        // Cette fonction ne devrait pas être appelée
                        System.Threading.Thread.Sleep(100);
                        return Enumerable.Range(1, 1000).Select(i => $"Item {i}").ToList();
                    });
                var cachedAccessTime = stopwatch.ElapsedMilliseconds;
                stopwatch.Stop();

                var speedImprovement = firstAccessTime > 0 ? (double)firstAccessTime / cachedAccessTime : 0;

                result.ExecutionTime = cachedAccessTime;
                result.ItemsProcessed = data2.Count;
                result.Success = true;
                result.Details = $"Premier accès: {firstAccessTime}ms, Accès avec cache: {cachedAccessTime}ms, Amélioration: {speedImprovement:F1}x";
                
                System.Diagnostics.Debug.WriteLine($"Performance Test - Cache: {result.Details}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Teste la réactivité de l'interface utilisateur
        /// </summary>
        public static async Task<PerformanceTestResult> TestUIReactivityPerformance()
        {
            var result = new PerformanceTestResult { TestName = "UI Reactivity Performance" };
            var stopwatch = new Stopwatch();

            try
            {
                var collection = PerformanceOptimizationService.CreateOptimizedCollection<Sale>();
                var updateCount = 0;

                // Écouter les changements de collection
                collection.CollectionChanged += (sender, e) => {
                    updateCount++;
                };

                stopwatch.Start();

                // Effectuer des opérations sur le thread UI
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    // Ajouter des éléments
                    for (int i = 0; i < 100; i++)
                    {
                        collection.Add(new Sale
                        {
                            SaleId = $"UI-TEST-{i}",
                            CustomerName = $"Test Client {i}",
                            Date = DateTime.Now,
                            Total = 100 + i
                        });
                    }

                    // Supprimer quelques éléments
                    for (int i = 0; i < 10; i++)
                    {
                        if (collection.Count > 0)
                            collection.RemoveAt(0);
                    }
                });

                stopwatch.Stop();

                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
                result.ItemsProcessed = updateCount;
                result.Success = true;
                result.Details = $"{updateCount} mises à jour UI en {stopwatch.ElapsedMilliseconds}ms, Collection finale: {collection.Count} éléments";
                
                System.Diagnostics.Debug.WriteLine($"Performance Test - UI Reactivity: {result.Details}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Exécute tous les tests de performance
        /// </summary>
        public static async Task<List<PerformanceTestResult>> RunAllPerformanceTests()
        {
            var results = new List<PerformanceTestResult>();

            System.Diagnostics.Debug.WriteLine("=== Début des tests de performance ===");

            results.Add(await TestObservableCollectionPerformance());
            results.Add(await TestDebouncedSearchPerformance());
            results.Add(await TestCachePerformance());
            results.Add(await TestUIReactivityPerformance());

            System.Diagnostics.Debug.WriteLine("=== Fin des tests de performance ===");

            // Résumé des résultats
            var successfulTests = results.Count(r => r.Success);
            var totalTime = results.Sum(r => r.ExecutionTime);
            
            System.Diagnostics.Debug.WriteLine($"Résumé: {successfulTests}/{results.Count} tests réussis, Temps total: {totalTime}ms");

            return results;
        }
    }

    /// <summary>
    /// Résultat d'un test de performance
    /// </summary>
    public class PerformanceTestResult
    {
        public string TestName { get; set; } = string.Empty;
        public bool Success { get; set; }
        public long ExecutionTime { get; set; }
        public int ItemsProcessed { get; set; }
        public string Details { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public override string ToString()
        {
            if (Success)
            {
                return $"{TestName}: ✅ {Details}";
            }
            else
            {
                return $"{TestName}: ❌ {ErrorMessage}";
            }
        }
    }
}