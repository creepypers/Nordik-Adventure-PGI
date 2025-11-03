using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Modèle représentant un produit dans le système de gestion des stocks
/// </summary>
public class Product : INotifyPropertyChanged
{
    private string _sku = string.Empty;
    private string _name = string.Empty;
    private string _category = string.Empty;
    private int _quantity;
    private int _threshold;
    private string _supplier = string.Empty;
    private decimal _salePrice;
    private decimal _costPrice;
    private ProductStatus _status;
    private int _reservedQuantity;
    private int _minimumStock;
    private string _supplierId = string.Empty;
    private DateTime _lastUpdated = DateTime.Now;

    /// <summary>
    /// Code SKU unique du produit
    /// </summary>
    public string SKU
    {
        get => _sku;
        set => SetProperty(ref _sku, value);
    }

    /// <summary>
    /// Nom du produit
    /// </summary>
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    /// <summary>
    /// Catégorie du produit
    /// </summary>
    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    /// <summary>
    /// Quantité actuelle en stock
    /// </summary>
    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetProperty(ref _quantity, value))
            {
                OnPropertyChanged(nameof(IsLowStock));
            }
        }
    }

    /// <summary>
    /// Seuil de réapprovisionnement
    /// </summary>
    public int Threshold
    {
        get => _threshold;
        set
        {
            if (SetProperty(ref _threshold, value))
            {
                OnPropertyChanged(nameof(IsLowStock));
            }
        }
    }

    /// <summary>
    /// Nom du fournisseur
    /// </summary>
    public string Supplier
    {
        get => _supplier;
        set => SetProperty(ref _supplier, value);
    }

    /// <summary>
    /// Prix de vente du produit
    /// </summary>
    public decimal SalePrice
    {
        get => _salePrice;
        set => SetProperty(ref _salePrice, value);
    }

    /// <summary>
    /// Coût d'achat du produit
    /// </summary>
    public decimal CostPrice
    {
        get => _costPrice;
        set => SetProperty(ref _costPrice, value);
    }

    /// <summary>
    /// Statut actuel du produit
    /// </summary>
    public ProductStatus Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    /// <summary>
    /// Quantité réservée (commandes en cours)
    /// </summary>
    public int ReservedQuantity
    {
        get => _reservedQuantity;
        set
        {
            if (SetProperty(ref _reservedQuantity, value))
            {
                OnPropertyChanged(nameof(AvailableStock));
            }
        }
    }

    /// <summary>
    /// Stock minimum requis
    /// </summary>
    public int MinimumStock
    {
        get => _minimumStock;
        set
        {
            if (SetProperty(ref _minimumStock, value))
            {
                OnPropertyChanged(nameof(NeedsReorder));
            }
        }
    }

    /// <summary>
    /// Identifiant du fournisseur
    /// </summary>
    public string SupplierId
    {
        get => _supplierId;
        set => SetProperty(ref _supplierId, value);
    }

    /// <summary>
    /// Date de dernière mise à jour
    /// </summary>
    public DateTime LastUpdated
    {
        get => _lastUpdated;
        set => SetProperty(ref _lastUpdated, value);
    }

    /// <summary>
    /// Indique si le produit est en stock faible (quantité <= seuil)
    /// </summary>
    public bool IsLowStock => Quantity <= Threshold;

    /// <summary>
    /// Valeur totale du stock pour ce produit (quantité × coût d'achat)
    /// </summary>
    public decimal TotalStockValue => Quantity * CostPrice;

    /// <summary>
    /// Quantité suggérée pour la commande de réapprovisionnement
    /// Calculée comme le double du seuil moins la quantité actuelle
    /// </summary>
    public int SuggestedOrderQuantity => Math.Max(0, (Threshold * 2) - Quantity);

    /// <summary>
    /// Marge brute en pourcentage selon la formule : ((Prix de vente − Coût d'achat) ÷ Prix de vente) × 100
    /// </summary>
    public decimal GrossMarginPercent => SalePrice > 0 ? Math.Round(((SalePrice - CostPrice) / SalePrice) * 100, 2) : 0;

    /// <summary>
    /// Stock disponible (quantité en entrepôt - quantité réservée)
    /// </summary>
    public int AvailableStock => Math.Max(0, Quantity - ReservedQuantity);

    /// <summary>
    /// Indique si le produit nécessite un réapprovisionnement
    /// </summary>
    public bool NeedsReorder => AvailableStock <= MinimumStock;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}