using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    public static class AccountingService
    {
        private static List<AccountingEntry> _entries = new();
        private static int _nextEntryNumber = 1;

        static AccountingService()
        {
            InitializeTestData();
        }

        #region CRUD Operations

        /// <summary>
        /// Récupère toutes les écritures comptables
        /// </summary>
        public static List<AccountingEntry> GetAllEntries()
        {
            Debug.WriteLine($"AccountingService: Récupération de {_entries.Count} écritures comptables");
            return new List<AccountingEntry>(_entries);
        }

        /// <summary>
        /// Récupère une écriture comptable par son ID
        /// </summary>
        public static AccountingEntry? GetEntryById(string entryId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                Debug.WriteLine("AccountingService: ID d'écriture invalide");
                throw new ArgumentException("L'ID de l'écriture ne peut pas être vide", nameof(entryId));
            }

            var entry = _entries.FirstOrDefault(e => e.EntryId == entryId);
            Debug.WriteLine($"AccountingService: Écriture {entryId} {(entry != null ? "trouvée" : "non trouvée")}");
            return entry;
        }

        /// <summary>
        /// Crée une nouvelle écriture comptable
        /// </summary>
        public static void CreateEntry(AccountingEntry entry)
        {
            if (entry == null)
                throw new ArgumentNullException(nameof(entry));

            ValidateEntry(entry);

            if (string.IsNullOrWhiteSpace(entry.EntryId))
            {
                entry.EntryId = GenerateEntryId();
            }

            if (_entries.Any(e => e.EntryId == entry.EntryId))
            {
                throw new InvalidOperationException($"Une écriture avec l'ID {entry.EntryId} existe déjà");
            }

            _entries.Add(entry);
            Debug.WriteLine($"AccountingService: Écriture créée - ID: {entry.EntryId}, Type: {entry.Type}, Montant: {entry.Debit + entry.Credit}");
        }

        /// <summary>
        /// Met à jour une écriture comptable existante
        /// </summary>
        public static void UpdateEntry(AccountingEntry entry)
        {
            if (entry == null)
                throw new ArgumentNullException(nameof(entry));

            ValidateEntry(entry);

            var existingEntry = _entries.FirstOrDefault(e => e.EntryId == entry.EntryId);
            if (existingEntry == null)
            {
                throw new InvalidOperationException($"Aucune écriture trouvée avec l'ID {entry.EntryId}");
            }

            var index = _entries.IndexOf(existingEntry);
            _entries[index] = entry;
            Debug.WriteLine($"AccountingService: Écriture mise à jour - ID: {entry.EntryId}");
        }

        /// <summary>
        /// Supprime une écriture comptable
        /// </summary>
        public static void DeleteEntry(string entryId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
                throw new ArgumentException("L'ID de l'écriture ne peut pas être vide", nameof(entryId));

            var entry = _entries.FirstOrDefault(e => e.EntryId == entryId);
            if (entry == null)
            {
                throw new InvalidOperationException($"Aucune écriture trouvée avec l'ID {entryId}");
            }

            _entries.Remove(entry);
            Debug.WriteLine($"AccountingService: Écriture supprimée - ID: {entryId}");
        }

        #endregion

        #region Search and Filter Methods

        /// <summary>
        /// Récupère les écritures par type
        /// </summary>
        public static List<AccountingEntry> GetEntriesByType(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                return new List<AccountingEntry>();

            var entries = _entries.Where(e => e.Type.Equals(type, StringComparison.OrdinalIgnoreCase)).ToList();
            Debug.WriteLine($"AccountingService: {entries.Count} écritures trouvées pour le type '{type}'");
            return entries;
        }

        /// <summary>
        /// Récupère les écritures par plage de dates
        /// </summary>
        public static List<AccountingEntry> GetEntriesByDateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
                throw new ArgumentException("La date de début doit être antérieure à la date de fin");

            var entries = _entries.Where(e => e.Date.Date >= startDate.Date && e.Date.Date <= endDate.Date).ToList();
            Debug.WriteLine($"AccountingService: {entries.Count} écritures trouvées entre {startDate:yyyy-MM-dd} et {endDate:yyyy-MM-dd}");
            return entries;
        }

        /// <summary>
        /// Récupère les écritures par catégorie
        /// </summary>
        public static List<AccountingEntry> GetEntriesByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return new List<AccountingEntry>();

            var entries = _entries.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            Debug.WriteLine($"AccountingService: {entries.Count} écritures trouvées pour la catégorie '{category}'");
            return entries;
        }

        #endregion

        #region Balance and Reports

        /// <summary>
        /// Calcule la balance comptable totale
        /// </summary>
        public static decimal CalculateBalance()
        {
            var totalDebits = _entries.Sum(e => e.Debit);
            var totalCredits = _entries.Sum(e => e.Credit);
            var balance = totalCredits - totalDebits;
            
            Debug.WriteLine($"AccountingService: Balance calculée - Débits: {totalDebits:C}, Crédits: {totalCredits:C}, Balance: {balance:C}");
            return balance;
        }

        /// <summary>
        /// Calcule la balance par catégorie
        /// </summary>
        public static Dictionary<string, decimal> GetBalanceByCategory()
        {
            var balanceByCategory = _entries
                .GroupBy(e => e.Category)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(e => e.Credit - e.Debit)
                );

            Debug.WriteLine($"AccountingService: Balance par catégorie calculée pour {balanceByCategory.Count} catégories");
            return balanceByCategory;
        }

        /// <summary>
        /// Obtient un résumé des totaux par type d'écriture
        /// </summary>
        public static Dictionary<string, decimal> GetTotalsByType()
        {
            var totalsByType = _entries
                .GroupBy(e => e.Type)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(e => e.Credit + e.Debit)
                );

            Debug.WriteLine($"AccountingService: Totaux par type calculés pour {totalsByType.Count} types");
            return totalsByType;
        }

        #endregion

        #region Automatic Entry Creation

        /// <summary>
        /// Crée une écriture comptable automatiquement depuis une vente
        /// </summary>
        public static AccountingEntry CreateEntryFromSale(Sale sale)
        {
            if (sale == null)
                throw new ArgumentNullException(nameof(sale));

            var entry = new AccountingEntry
            {
                EntryId = GenerateEntryId(),
                Date = sale.Date,
                Type = "Vente",
                Description = $"Vente à {sale.CustomerName}",
                Reference = sale.SaleId,
                Debit = 0,
                Credit = sale.Total,
                Category = "Revenus"
            };

            CreateEntry(entry);
            Debug.WriteLine($"AccountingService: Écriture créée automatiquement depuis la vente {sale.SaleId}");
            return entry;
        }

        /// <summary>
        /// Crée une écriture comptable automatiquement depuis un paiement
        /// </summary>
        public static AccountingEntry CreateEntryFromPayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            var entry = new AccountingEntry
            {
                EntryId = GenerateEntryId(),
                Date = payment.PaymentDate,
                Type = "Paiement",
                Description = $"Paiement reçu de {payment.CustomerName} - {payment.PaymentMethod}",
                Reference = payment.PaymentId,
                Debit = 0,
                Credit = payment.Amount,
                Category = "Encaissements"
            };

            CreateEntry(entry);
            Debug.WriteLine($"AccountingService: Écriture créée automatiquement depuis le paiement {payment.PaymentId}");
            return entry;
        }

        #endregion

        #region Private Helper Methods

        private static void ValidateEntry(AccountingEntry entry)
        {
            if (string.IsNullOrWhiteSpace(entry.Type))
                throw new ArgumentException("Le type d'écriture est obligatoire");

            if (string.IsNullOrWhiteSpace(entry.Description))
                throw new ArgumentException("La description de l'écriture est obligatoire");

            if (entry.Debit < 0 || entry.Credit < 0)
                throw new ArgumentException("Les montants débit et crédit ne peuvent pas être négatifs");

            if (entry.Debit > 0 && entry.Credit > 0)
                throw new ArgumentException("Une écriture ne peut pas avoir à la fois un débit et un crédit");

            if (entry.Debit == 0 && entry.Credit == 0)
                throw new ArgumentException("Une écriture doit avoir soit un débit soit un crédit");
        }

        private static string GenerateEntryId()
        {
            return $"ECR{_nextEntryNumber++:D6}";
        }

        private static void InitializeTestData()
        {
            Debug.WriteLine("AccountingService: Initialisation des données de test");

            var testEntries = new List<AccountingEntry>
            {
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-30),
                    Type = "Vente",
                    Description = "Vente équipement ski - Jean Dupont",
                    Reference = "VTE001",
                    Debit = 0,
                    Credit = 1250.00m,
                    Category = "Revenus"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-28),
                    Type = "Paiement",
                    Description = "Paiement reçu - Jean Dupont",
                    Reference = "PAY001",
                    Debit = 0,
                    Credit = 1250.00m,
                    Category = "Encaissements"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-25),
                    Type = "Achat",
                    Description = "Achat stock équipements",
                    Reference = "ACH001",
                    Debit = 5000.00m,
                    Credit = 0,
                    Category = "Achats"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-20),
                    Type = "Vente",
                    Description = "Vente forfait aventure - Marie Martin",
                    Reference = "VTE002",
                    Debit = 0,
                    Credit = 850.00m,
                    Category = "Revenus"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-18),
                    Type = "Salaire",
                    Description = "Salaire guide montagne - Pierre Laval",
                    Reference = "SAL001",
                    Debit = 3200.00m,
                    Credit = 0,
                    Category = "Charges Personnel"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-15),
                    Type = "Vente",
                    Description = "Vente matériel camping - Sophie Tremblay",
                    Reference = "VTE003",
                    Debit = 0,
                    Credit = 675.50m,
                    Category = "Revenus"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-12),
                    Type = "Autre",
                    Description = "Frais bancaires",
                    Reference = "FRB001",
                    Debit = 45.00m,
                    Credit = 0,
                    Category = "Frais Bancaires"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-10),
                    Type = "Paiement",
                    Description = "Paiement reçu - Marie Martin",
                    Reference = "PAY002",
                    Debit = 0,
                    Credit = 850.00m,
                    Category = "Encaissements"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-8),
                    Type = "Vente",
                    Description = "Vente cours escalade - Groupe Aventuriers",
                    Reference = "VTE004",
                    Debit = 0,
                    Credit = 1800.00m,
                    Category = "Revenus"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-5),
                    Type = "Autre",
                    Description = "Assurance équipements",
                    Reference = "ASS001",
                    Debit = 450.00m,
                    Credit = 0,
                    Category = "Assurances"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-3),
                    Type = "Paiement",
                    Description = "Paiement reçu - Sophie Tremblay",
                    Reference = "PAY003",
                    Debit = 0,
                    Credit = 675.50m,
                    Category = "Encaissements"
                },
                new AccountingEntry
                {
                    EntryId = GenerateEntryId(),
                    Date = DateTime.Now.AddDays(-1),
                    Type = "Vente",
                    Description = "Vente équipement randonnée - Luc Bergeron",
                    Reference = "VTE005",
                    Debit = 0,
                    Credit = 425.75m,
                    Category = "Revenus"
                }
            };

            foreach (var entry in testEntries)
            {
                _entries.Add(entry);
            }

            Debug.WriteLine($"AccountingService: {_entries.Count} écritures de test créées");
        }

        #endregion
    }
}