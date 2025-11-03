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
        /// Génère un ID unique pour une nouvelle interaction
        /// </summary>
        private static string GenerateInteractionId()
        {
            return $"INT-{_nextInteractionNumber++:D3}";
        }

        /// <summary>
        /// Charge des interactions d'exemple
        /// </summary>
        private static void LoadSampleInteractions()
        {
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
                    CreatedBy = "Marie Dubois"
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-002",
                    CustomerId = "CUST-001",
                    Date = DateTime.Now.AddDays(-10),
                    Type = "Vente",
                    Subject = "Vente d'équipement d'hiver",
                    Description = "Vente de raquettes MSR Lightning Ascent et bâtons de randonnée Black Diamond.",
                    CreatedBy = "Pierre Gagnon"
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-003",
                    CustomerId = "CUST-002",
                    Date = DateTime.Now.AddDays(-8),
                    Type = "Courriel",
                    Subject = "Suivi de commande",
                    Description = "Envoi de la confirmation de livraison et demande de feedback sur les produits reçus.",
                    CreatedBy = "Sophie Lavoie"
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-004",
                    CustomerId = "CUST-003",
                    Date = DateTime.Now.AddDays(-5),
                    Type = "Rencontre",
                    Subject = "Consultation pour expédition groupe",
                    Description = "Rencontre en magasin pour planifier l'équipement nécessaire pour une expédition de groupe de 12 personnes.",
                    CreatedBy = "Marc Bouchard"
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-005",
                    CustomerId = "CUST-004",
                    Date = DateTime.Now.AddDays(-3),
                    Type = "Appel",
                    Subject = "Demande de devis",
                    Description = "Demande de devis pour équipement de camping d'hiver pour le club de plein air.",
                    CreatedBy = "Isabelle Roy"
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
                },
                new CustomerInteraction
                {
                    InteractionId = "INT-007",
                    CustomerId = "CUST-005",
                    Date = DateTime.Now.AddDays(-1),
                    Type = "Courriel",
                    Subject = "Catalogue printemps 2024",
                    Description = "Envoi du nouveau catalogue printemps avec les nouveautés en équipement d'escalade.",
                    CreatedBy = "Marie Dubois"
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
                }
            };

            _nextInteractionNumber = 9; // Prochaine interaction sera INT-009
        }
    }
}