using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les interactions client
    /// </summary>
    public static class InteractionService
    {
        private static List<CustomerInteraction> _interactions = new();
        private static int _nextInteractionNumber = 1;

        static InteractionService()
        {
            LoadSampleInteractions();
        }

        /// <summary>
        /// Obtient toutes les interactions
        /// </summary>
        public static List<CustomerInteraction> GetAllInteractions()
        {
            return _interactions.ToList();
        }

        /// <summary>
        /// Trouve une interaction par son ID
        /// </summary>
        public static CustomerInteraction? GetInteractionById(string interactionId)
        {
            return _interactions.FirstOrDefault(i => i.InteractionId.Equals(interactionId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Crée une nouvelle interaction
        /// </summary>
        public static void CreateInteraction(CustomerInteraction interaction)
        {
            if (string.IsNullOrEmpty(interaction.InteractionId))
            {
                interaction.InteractionId = GenerateInteractionId();
            }

            if (!_interactions.Any(i => i.InteractionId.Equals(interaction.InteractionId, StringComparison.OrdinalIgnoreCase)))
            {
                _interactions.Add(interaction);
            }
        }

        /// <summary>
        /// Met à jour une interaction existante
        /// </summary>
        public static void UpdateInteraction(CustomerInteraction interaction)
        {
            var existingInteraction = GetInteractionById(interaction.InteractionId);
            if (existingInteraction != null)
            {
                var index = _interactions.IndexOf(existingInteraction);
                _interactions[index] = interaction;
            }
        }

        /// <summary>
        /// Supprime une interaction
        /// </summary>
        public static void DeleteInteraction(string interactionId)
        {
            var interaction = GetInteractionById(interactionId);
            if (interaction != null)
            {
                _interactions.Remove(interaction);
            }
        }

        /// <summary>
        /// Obtient les interactions d'un client spécifique
        /// </summary>
        public static List<CustomerInteraction> GetInteractionsByCustomer(string customerId)
        {
            return _interactions.Where(i => i.CustomerId.Equals(customerId, StringComparison.OrdinalIgnoreCase))
                               .OrderByDescending(i => i.Date)
                               .ToList();
        }

        /// <summary>
        /// Obtient les interactions par type
        /// </summary>
        public static List<CustomerInteraction> GetInteractionsByType(string type)
        {
            return _interactions.Where(i => i.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
                               .OrderByDescending(i => i.Date)
                               .ToList();
        }

        /// <summary>
        /// Obtient les interactions dans une plage de dates
        /// </summary>
        public static List<CustomerInteraction> GetInteractionsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _interactions.Where(i => i.Date >= startDate && i.Date <= endDate)
                               .OrderByDescending(i => i.Date)
                               .ToList();
        }

        /// <summary>
        /// Obtient les interactions récentes (derniers 30 jours)
        /// </summary>
        public static List<CustomerInteraction> GetRecentInteractions(int days = 30)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            return _interactions.Where(i => i.Date >= cutoffDate)
                               .OrderByDescending(i => i.Date)
                               .ToList();
        }

        /// <summary>
        /// Obtient les interactions avec ratings
        /// </summary>
        public static List<CustomerInteraction> GetInteractionsWithRatings()
        {
            return _interactions.Where(i => i.HasRating)
                               .OrderByDescending(i => i.Date)
                               .ToList();
        }

        /// <summary>
        /// Obtient les interactions avec ratings faibles (≤ seuil)
        /// </summary>
        public static List<CustomerInteraction> GetLowRatingInteractions(decimal threshold = 3.0m)
        {
            return _interactions.Where(i => i.HasRating && i.Rating <= threshold)
                               .OrderByDescending(i => i.Date)
                               .ToList();
        }

        /// <summary>
        /// Obtient la moyenne des ratings pour un client
        /// </summary>
        public static decimal? GetAverageRatingForCustomer(string customerId)
        {
            var customerInteractions = _interactions.Where(i => i.CustomerId.Equals(customerId, StringComparison.OrdinalIgnoreCase) && i.HasRating);
            
            if (!customerInteractions.Any())
                return null;

            return customerInteractions.Average(i => i.Rating!.Value);
        }

        /// <summary>
        /// Obtient la moyenne générale des ratings
        /// </summary>
        public static decimal? GetOverallAverageRating()
        {
            var ratedInteractions = _interactions.Where(i => i.HasRating);
            
            if (!ratedInteractions.Any())
                return null;

            return ratedInteractions.Average(i => i.Rating!.Value);
        }

        /// <summary>
        /// Met à jour le rating d'une interaction
        /// </summary>
        public static bool UpdateInteractionRating(string interactionId, decimal rating)
        {
            if (rating < 1 || rating > 5)
                return false;

            var interaction = GetInteractionById(interactionId);
            if (interaction != null)
            {
                interaction.Rating = rating;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Génère un ID unique pour une nouvelle interaction
        /// </summary>
        private static string GenerateInteractionId()
        {
            return $"INT-{_nextInteractionNumber++:D3}";
        }

        /// <summary>
        /// Charge des interactions d'exemple avec ratings variés
        /// </summary>
        private static void LoadSampleInteractions()
        {
            var random = new Random(42); // Seed fixe pour des résultats reproductibles
            
            _interactions = new List<CustomerInteraction>
            {
                new CustomerInteraction
                {
                    InteractionId = "INT-001",
                    CustomerId = "CUST-001",
                    Date = DateTime.Now.AddDays(-15),
                    Type = "Appel",
                    Subject = "Demande d'information sur les raquettes",
                    Description = "Le client s'informe sur les différents modèles de raquettes disponibles pour une expédition en février.",
                    CreatedBy = "Marie Dubois",
                    Rating = GenerateRandomRating(random, 4.0m, 5.0m) // Bon service
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-002",
                    CustomerId = "CUST-001",
                    Date = DateTime.Now.AddDays(-10),
                    Type = "Vente",
                    Subject = "Vente d'équipement d'hiver",
                    Description = "Vente de raquettes MSR Lightning Ascent et bâtons de randonnée Black Diamond.",
                    CreatedBy = "Pierre Gagnon",
                    Rating = GenerateRandomRating(random, 4.5m, 5.0m) // Excellente vente
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-003",
                    CustomerId = "CUST-002",
                    Date = DateTime.Now.AddDays(-8),
                    Type = "Courriel",
                    Subject = "Suivi de commande",
                    Description = "Envoi de la confirmation de livraison et demande de feedback sur les produits reçus.",
                    CreatedBy = "Sophie Lavoie",
                    Rating = GenerateRandomRating(random, 3.5m, 4.5m) // Service correct
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-004",
                    CustomerId = "CUST-003",
                    Date = DateTime.Now.AddDays(-5),
                    Type = "Rencontre",
                    Subject = "Consultation pour expédition groupe",
                    Description = "Rencontre en magasin pour planifier l'équipement nécessaire pour une expédition de groupe de 12 personnes.",
                    CreatedBy = "Marc Bouchard",
                    Rating = GenerateRandomRating(random, 4.0m, 5.0m) // Bonne consultation
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-005",
                    CustomerId = "CUST-004",
                    Date = DateTime.Now.AddDays(-3),
                    Type = "Appel",
                    Subject = "Demande de devis",
                    Description = "Demande de devis pour équipement de camping d'hiver pour le club de plein air.",
                    CreatedBy = "Isabelle Roy",
                    Rating = GenerateRandomRating(random, 2.0m, 3.0m) // Service décevant - rating faible
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-006",
                    CustomerId = "CUST-002",
                    Date = DateTime.Now.AddDays(-2),
                    Type = "Paiement",
                    Subject = "Paiement facture INV-002",
                    Description = "Réception du paiement complet pour la facture INV-002. Montant: 207,00 $",
                    CreatedBy = "Système"
                    // Pas de rating pour les paiements automatiques
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-007",
                    CustomerId = "CUST-005",
                    Date = DateTime.Now.AddDays(-1),
                    Type = "Courriel",
                    Subject = "Catalogue printemps 2024",
                    Description = "Envoi du nouveau catalogue printemps avec les nouveautés en équipement d'escalade.",
                    CreatedBy = "Marie Dubois",
                    Rating = GenerateRandomRating(random, 3.0m, 4.0m) // Communication standard
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-008",
                    CustomerId = "CUST-006",
                    Date = DateTime.Now,
                    Type = "Autre",
                    Subject = "Inscription à la newsletter",
                    Description = "Le client s'est inscrit à notre newsletter pour recevoir les promotions et nouveautés.",
                    CreatedBy = "Système"
                    // Pas de rating pour les inscriptions automatiques
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-009",
                    CustomerId = "CUST-007",
                    Date = DateTime.Now.AddDays(-12),
                    Type = "Appel",
                    Subject = "Plainte sur produit défectueux",
                    Description = "Le client signale un problème avec ses bottes d'hiver achetées le mois dernier.",
                    CreatedBy = "Pierre Gagnon",
                    Rating = GenerateRandomRating(random, 1.5m, 2.5m) // Mauvaise expérience - rating très faible
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-010",
                    CustomerId = "CUST-008",
                    Date = DateTime.Now.AddDays(-6),
                    Type = "Rencontre",
                    Subject = "Conseil équipement escalade",
                    Description = "Consultation personnalisée pour choisir l'équipement d'escalade adapté au niveau débutant.",
                    CreatedBy = "Marc Bouchard",
                    Rating = GenerateRandomRating(random, 4.5m, 5.0m) // Excellent conseil
                }
            };

            _nextInteractionNumber = 11; // Prochaine interaction sera INT-011
        }

        /// <summary>
        /// Génère un rating aléatoire dans une plage donnée
        /// </summary>
        private static decimal GenerateRandomRating(Random random, decimal min, decimal max)
        {
            var range = max - min;
            var randomValue = (decimal)random.NextDouble() * range + min;
            return Math.Round(randomValue, 1); // Arrondi à 1 décimale
        }
    }
}