using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour optimiser les performances et la réactivité de l'interface utilisateur
    /// </summary>
    public static class PerformanceOptimizationService
    {
        private static readonly Dictionary<string, DateTime> _lastSearchTimes = new();
        private const int SEARCH_DEBOUNCE_MS = 300;

        /// <summary>
        /// Crée une ObservableCollection optimisée avec gestion des événements
        /// </summary>
        public static ObservableCollection<T> CreateOptimizedCollection<T>() where T : INotifyPropertyChanged
        {
            var collection = new ObservableCollection<T>();
            
            // Optimiser les notifications de changement
            collection.CollectionChanged += (sender, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (INotifyPropertyChanged item in e.NewItems)
                    {
                        item.PropertyChanged += OnItemPropertyChanged;
                    }
                }
                
                if (e.OldItems != null)
                {
                    foreach (INotifyPropertyChanged item in e.OldItems)
                    {
                        item.PropertyChanged -= OnItemPropertyChanged;
                    }
                }
            };
            
            return collection;
        }

        private static void OnItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // Log des changements pour le débogage
            System.Diagnostics.Debug.WriteLine($"Property changed: {sender?.GetType().Name}.{e.PropertyName}");
        }

        /// <summary>
        /// Effectue une recherche avec debouncing pour éviter les recherches trop fréquentes
        /// </summary>
        public static async Task<IEnumerable<T>> DebouncedSearch<T>(
            string searchKey,
            string searchText,
            IEnumerable<T> source,
            Func<T, string, bool> predicate)
        {
            _lastSearchTimes[searchKey] = DateTime.Now;
            var searchTime = _lastSearchTimes[searchKey];

            // Attendre le délai de debouncing
            await Task.Delay(SEARCH_DEBOUNCE_MS);

            // Vérifier si une nouvelle recherche a été lancée entre temps
            if (_lastSearchTimes.ContainsKey(searchKey) && _lastSearchTimes[searchKey] > searchTime)
            {
                return Enumerable.Empty<T>();
            }

            // Effectuer la recherche
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return source;
            }

            return source.Where(item => predicate(item, searchText.ToLower()));
        }

        /// <summary>
        /// Met à jour une ObservableCollection de manière optimisée
        /// </summary>
        public static void UpdateCollectionOptimized<T>(
            ObservableCollection<T> target,
            IEnumerable<T> source,
            IEqualityComparer<T> comparer = null)
        {
            comparer ??= EqualityComparer<T>.Default;
            
            var sourceList = source.ToList();
            
            // Supprimer les éléments qui ne sont plus dans la source
            for (int i = target.Count - 1; i >= 0; i--)
            {
                if (!sourceList.Contains(target[i], comparer))
                {
                    target.RemoveAt(i);
                }
            }
            
            // Ajouter les nouveaux éléments
            foreach (var item in sourceList)
            {
                if (!target.Contains(item, comparer))
                {
                    target.Add(item);
                }
            }
        }

        /// <summary>
        /// Applique des filtres de manière optimisée
        /// </summary>
        public static IEnumerable<T> ApplyFiltersOptimized<T>(
            IEnumerable<T> source,
            params Func<T, bool>[] filters)
        {
            var result = source;
            
            foreach (var filter in filters)
            {
                result = result.Where(filter);
            }
            
            return result;
        }

        /// <summary>
        /// Exécute une action sur le thread UI de manière sécurisée
        /// </summary>
        public static void ExecuteOnUIThread(Action action)
        {
            if (System.Windows.Application.Current?.Dispatcher?.CheckAccess() == true)
            {
                action();
            }
            else
            {
                System.Windows.Application.Current?.Dispatcher?.Invoke(action);
            }
        }

        /// <summary>
        /// Classe de base optimisée pour les ViewModels avec INotifyPropertyChanged
        /// </summary>
        public abstract class OptimizedViewModelBase : INotifyPropertyChanged
        {
            private readonly Dictionary<string, object> _propertyValues = new();
            
            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            protected bool SetProperty<T>(T value, [CallerMemberName] string propertyName = null)
            {
                if (_propertyValues.TryGetValue(propertyName, out var currentValue))
                {
                    if (EqualityComparer<T>.Default.Equals((T)currentValue, value))
                        return false;
                }

                _propertyValues[propertyName] = value;
                OnPropertyChanged(propertyName);
                return true;
            }

            protected T GetProperty<T>([CallerMemberName] string propertyName = null)
            {
                if (_propertyValues.TryGetValue(propertyName, out var value))
                {
                    return (T)value;
                }
                return default(T);
            }
        }

        /// <summary>
        /// Gestionnaire de cache pour améliorer les performances des requêtes répétées
        /// </summary>
        public static class CacheManager
        {
            private static readonly Dictionary<string, (DateTime timestamp, object data)> _cache = new();
            private const int CACHE_DURATION_MINUTES = 5;

            public static T GetOrSet<T>(string key, Func<T> factory)
            {
                if (_cache.TryGetValue(key, out var cached))
                {
                    if (DateTime.Now - cached.timestamp < TimeSpan.FromMinutes(CACHE_DURATION_MINUTES))
                    {
                        return (T)cached.data;
                    }
                }

                var data = factory();
                _cache[key] = (DateTime.Now, data);
                return data;
            }

            public static void InvalidateCache(string key = null)
            {
                if (key == null)
                {
                    _cache.Clear();
                }
                else
                {
                    _cache.Remove(key);
                }
            }
        }
    }
}