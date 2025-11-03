using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Gestionnaire central des événements système pour la communication asynchrone entre modules
    /// </summary>
    public class SystemEventManager : ISystemEventManager
    {
        private readonly ConcurrentDictionary<Type, List<Func<SystemEventBase, Task>>> _eventHandlers;
        private readonly List<SystemEventBase> _eventHistory;
        private readonly object _lockObject = new object();

        public SystemEventManager()
        {
            _eventHandlers = new ConcurrentDictionary<Type, List<Func<SystemEventBase, Task>>>();
            _eventHistory = new List<SystemEventBase>();
        }

        /// <summary>
        /// Publie un événement de manière asynchrone
        /// </summary>
        /// <typeparam name="T">Type d'événement</typeparam>
        /// <param name="eventData">Données de l'événement</param>
        public async Task PublishEventAsync<T>(T eventData) where T : SystemEventBase
        {
            if (eventData == null) return;

            // Ajouter à l'historique
            lock (_lockObject)
            {
                _eventHistory.Add(eventData);
                
                // Limiter l'historique à 1000 événements pour éviter la surcharge mémoire
                if (_eventHistory.Count > 1000)
                {
                    _eventHistory.RemoveAt(0);
                }
            }

            // Obtenir les gestionnaires pour ce type d'événement
            var eventType = typeof(T);
            if (_eventHandlers.TryGetValue(eventType, out var handlers))
            {
                // Exécuter tous les gestionnaires en parallèle
                var tasks = new List<Task>();
                foreach (var handler in handlers)
                {
                    tasks.Add(ExecuteHandlerSafely(handler, eventData));
                }

                await Task.WhenAll(tasks);
            }

            // Déclencher l'événement générique pour les auditeurs globaux
            OnEventPublished?.Invoke(eventData);
        }

        /// <summary>
        /// Souscrit à un type d'événement spécifique
        /// </summary>
        /// <typeparam name="T">Type d'événement</typeparam>
        /// <param name="handler">Gestionnaire d'événement</param>
        public void Subscribe<T>(Func<T, Task> handler) where T : SystemEventBase
        {
            var eventType = typeof(T);
            var wrappedHandler = new Func<SystemEventBase, Task>(async (eventData) =>
            {
                if (eventData is T typedEvent)
                {
                    await handler(typedEvent);
                }
            });

            _eventHandlers.AddOrUpdate(eventType,
                new List<Func<SystemEventBase, Task>> { wrappedHandler },
                (key, existingHandlers) =>
                {
                    existingHandlers.Add(wrappedHandler);
                    return existingHandlers;
                });
        }

        /// <summary>
        /// Souscrit à un type d'événement avec un gestionnaire synchrone
        /// </summary>
        /// <typeparam name="T">Type d'événement</typeparam>
        /// <param name="handler">Gestionnaire d'événement synchrone</param>
        public void Subscribe<T>(Action<T> handler) where T : SystemEventBase
        {
            Subscribe<T>(eventData =>
            {
                handler(eventData);
                return Task.CompletedTask;
            });
        }

        /// <summary>
        /// Obtient l'historique des événements
        /// </summary>
        /// <param name="count">Nombre d'événements à retourner (par défaut 100)</param>
        /// <returns>Liste des derniers événements</returns>
        public List<SystemEventBase> GetEventHistory(int count = 100)
        {
            lock (_lockObject)
            {
                var startIndex = Math.Max(0, _eventHistory.Count - count);
                var result = new List<SystemEventBase>();
                
                for (int i = startIndex; i < _eventHistory.Count; i++)
                {
                    result.Add(_eventHistory[i]);
                }
                
                return result;
            }
        }

        /// <summary>
        /// Obtient l'historique des événements d'un type spécifique
        /// </summary>
        /// <typeparam name="T">Type d'événement</typeparam>
        /// <param name="count">Nombre d'événements à retourner</param>
        /// <returns>Liste des derniers événements du type spécifié</returns>
        public List<T> GetEventHistory<T>(int count = 100) where T : SystemEventBase
        {
            lock (_lockObject)
            {
                var result = new List<T>();
                
                // Parcourir l'historique en sens inverse pour obtenir les plus récents
                for (int i = _eventHistory.Count - 1; i >= 0 && result.Count < count; i--)
                {
                    if (_eventHistory[i] is T typedEvent)
                    {
                        result.Add(typedEvent);
                    }
                }
                
                result.Reverse(); // Remettre dans l'ordre chronologique
                return result;
            }
        }

        /// <summary>
        /// Vide l'historique des événements
        /// </summary>
        public void ClearEventHistory()
        {
            lock (_lockObject)
            {
                _eventHistory.Clear();
            }
        }

        /// <summary>
        /// Événement déclenché lors de la publication d'un événement
        /// </summary>
        public event Action<SystemEventBase>? OnEventPublished;

        /// <summary>
        /// Exécute un gestionnaire d'événement de manière sécurisée
        /// </summary>
        private async Task ExecuteHandlerSafely(Func<SystemEventBase, Task> handler, SystemEventBase eventData)
        {
            try
            {
                await handler(eventData);
            }
            catch (Exception ex)
            {
                // Log l'erreur mais ne pas interrompre les autres gestionnaires
                Console.WriteLine($"Erreur lors de l'exécution du gestionnaire d'événement: {ex.Message}");
                // TODO: Utiliser un logger approprié
            }
        }
    }

    /// <summary>
    /// Interface pour le gestionnaire d'événements système
    /// </summary>
    public interface ISystemEventManager
    {
        /// <summary>
        /// Publie un événement de manière asynchrone
        /// </summary>
        Task PublishEventAsync<T>(T eventData) where T : SystemEventBase;

        /// <summary>
        /// Souscrit à un type d'événement avec un gestionnaire asynchrone
        /// </summary>
        void Subscribe<T>(Func<T, Task> handler) where T : SystemEventBase;

        /// <summary>
        /// Souscrit à un type d'événement avec un gestionnaire synchrone
        /// </summary>
        void Subscribe<T>(Action<T> handler) where T : SystemEventBase;

        /// <summary>
        /// Obtient l'historique des événements
        /// </summary>
        List<SystemEventBase> GetEventHistory(int count = 100);

        /// <summary>
        /// Obtient l'historique des événements d'un type spécifique
        /// </summary>
        List<T> GetEventHistory<T>(int count = 100) where T : SystemEventBase;

        /// <summary>
        /// Vide l'historique des événements
        /// </summary>
        void ClearEventHistory();

        /// <summary>
        /// Événement déclenché lors de la publication d'un événement
        /// </summary>
        event Action<SystemEventBase>? OnEventPublished;
    }
}