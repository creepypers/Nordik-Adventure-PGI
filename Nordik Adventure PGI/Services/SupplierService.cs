using System.Collections.ObjectModel;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour la gestion des fournisseurs
    /// </summary>
    public class SupplierService
    {
        private static readonly List<Supplier> _suppliers = new();

        static SupplierService()
        {
            InitializeDefaultSuppliers();
        }

        /// <summary>
        /// Initialise les fournisseurs par défaut
        /// </summary>
        private static void InitializeDefaultSuppliers()
        {
            if (!_suppliers.Any())
            {
                _suppliers.AddRange(new[]
                {
                    new Supplier
                    {
                        SupplierId = "SUP001",
                        Name = "Équipements Nordiques Inc.",
                        ContactEmail = "commandes@equipements-nordiques.ca",
                        ContactPhone = "(514) 555-0101",
                        Address = "123 Rue de l'Aventure",
                        City = "Montréal",
                        Province = "QC",
                        PostalCode = "H1A 1A1",
                        Country = "Canada",
                        IsActive = true,
                        Notes = "Fournisseur principal pour équipements de camping",
                        CreatedDate = DateTime.Now.AddDays(-60)
                    },
                    new Supplier
                    {
                        SupplierId = "SUP002",
                        Name = "Chaussures Aventure Québec",
                        ContactEmail = "info@chaussures-aventure.qc.ca",
                        ContactPhone = "(418) 555-0202",
                        Address = "456 Boulevard des Explorateurs",
                        City = "Québec",
                        Province = "QC",
                        PostalCode = "G1R 2R2",
                        Country = "Canada",
                        IsActive = true,
                        Notes = "Spécialisé en chaussures de randonnée",
                        CreatedDate = DateTime.Now.AddDays(-45)
                    },
                    new Supplier
                    {
                        SupplierId = "SUP003",
                        Name = "Vêtements Techniques Canada",
                        ContactEmail = "ventes@vetements-techniques.ca",
                        ContactPhone = "(604) 555-0303",
                        Address = "789 Avenue des Montagnes",
                        City = "Vancouver",
                        Province = "BC",
                        PostalCode = "V6B 3B3",
                        Country = "Canada",
                        IsActive = true,
                        Notes = "Vêtements techniques et d'extérieur",
                        CreatedDate = DateTime.Now.AddDays(-30)
                    },
                    new Supplier
                    {
                        SupplierId = "SUP004",
                        Name = "Éclairage Portable Pro",
                        ContactEmail = "commandes@eclairage-pro.ca",
                        ContactPhone = "(403) 555-0404",
                        Address = "321 Rue de la Lumière",
                        City = "Calgary",
                        Province = "AB",
                        PostalCode = "T2P 4P4",
                        Country = "Canada",
                        IsActive = true,
                        Notes = "Spécialiste en éclairage portable et lanternes",
                        CreatedDate = DateTime.Now.AddDays(-20)
                    },
                    new Supplier
                    {
                        SupplierId = "SUP005",
                        Name = "Accessoires Aventure Plus",
                        ContactEmail = "service@aventure-plus.ca",
                        ContactPhone = "(902) 555-0505",
                        Address = "654 Chemin des Découvertes",
                        City = "Halifax",
                        Province = "NS",
                        PostalCode = "B3H 5H5",
                        Country = "Canada",
                        IsActive = true,
                        Notes = "Accessoires divers pour activités de plein air",
                        CreatedDate = DateTime.Now.AddDays(-15)
                    }
                });
            }
        }

        /// <summary>
        /// Obtient tous les fournisseurs
        /// </summary>
        public List<Supplier> GetAllSuppliers()
        {
            return _suppliers.ToList();
        }

        /// <summary>
        /// Obtient les fournisseurs actifs
        /// </summary>
        public List<Supplier> GetActiveSuppliers()
        {
            return _suppliers.Where(s => s.IsActive).ToList();
        }

        /// <summary>
        /// Obtient un fournisseur par son ID
        /// </summary>
        public Supplier? GetSupplierById(string supplierId)
        {
            return _suppliers.FirstOrDefault(s => s.SupplierId == supplierId);
        }

        /// <summary>
        /// Obtient un fournisseur par son nom
        /// </summary>
        public Supplier? GetSupplierByName(string name)
        {
            return _suppliers.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Ajoute un nouveau fournisseur
        /// </summary>
        public void AddSupplier(Supplier supplier)
        {
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));

            if (string.IsNullOrWhiteSpace(supplier.Name))
                throw new ArgumentException("Le nom du fournisseur est obligatoire.");

            if (_suppliers.Any(s => s.Name.Equals(supplier.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Un fournisseur avec ce nom existe déjà.");

            _suppliers.Add(supplier);
        }

        /// <summary>
        /// Met à jour un fournisseur existant
        /// </summary>
        public void UpdateSupplier(Supplier supplier)
        {
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));

            var existingSupplier = _suppliers.FirstOrDefault(s => s.SupplierId == supplier.SupplierId);
            if (existingSupplier == null)
                throw new InvalidOperationException("Fournisseur non trouvé.");

            // Vérifier si le nom n'est pas déjà utilisé par un autre fournisseur
            if (_suppliers.Any(s => s.SupplierId != supplier.SupplierId && 
                               s.Name.Equals(supplier.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Un autre fournisseur avec ce nom existe déjà.");

            var index = _suppliers.IndexOf(existingSupplier);
            _suppliers[index] = supplier;
        }

        /// <summary>
        /// Supprime un fournisseur
        /// </summary>
        public void DeleteSupplier(string supplierId)
        {
            var supplier = _suppliers.FirstOrDefault(s => s.SupplierId == supplierId);
            if (supplier != null)
            {
                _suppliers.Remove(supplier);
            }
        }

        /// <summary>
        /// Supprime un fournisseur
        /// </summary>
        public void DeleteSupplier(Supplier supplier)
        {
            if (supplier != null)
            {
                _suppliers.Remove(supplier);
            }
        }

        /// <summary>
        /// Obtient le nombre de fournisseurs actifs
        /// </summary>
        public int GetActiveSuppliersCount()
        {
            return _suppliers.Count(s => s.IsActive);
        }

        /// <summary>
        /// Obtient le nombre de fournisseurs créés récemment (7 derniers jours)
        /// </summary>
        public int GetRecentSuppliersCount()
        {
            var sevenDaysAgo = DateTime.Now.AddDays(-7);
            return _suppliers.Count(s => s.CreatedDate >= sevenDaysAgo);
        }

        /// <summary>
        /// Vérifie si un fournisseur existe par son nom
        /// </summary>
        public bool SupplierExists(string name)
        {
            return _suppliers.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}