using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Modèle contenant les données de synthèse pour le tableau de bord
/// </summary>
public class DashboardSummary : INotifyPropertyChanged
{
    private decimal _totalStockValue;
    private int _productsToRestock;
    private int _activeSuppliers;
    private ObservableCollection<CategoryStock> _stockByCategory;

    public DashboardSummary()
    {
        _stockByCategory = new ObservableCollection<CategoryStock>();
    }

    /// <summary>
    /// Valeur totale du stock en dollars
    /// </summary>
    public decimal TotalStockValue
    {
        get => _totalStockValue;
        set => SetProperty(ref _totalStockValue, value);
    }

    /// <summary>
    /// Nombre de produits nécessitant un réapprovisionnement
    /// </summary>
    public int ProductsToRestock
    {
        get => _productsToRestock;
        set => SetProperty(ref _productsToRestock, value);
    }

    /// <summary>
    /// Nombre de fournisseurs actifs
    /// </summary>
    public int ActiveSuppliers
    {
        get => _activeSuppliers;
        set => SetProperty(ref _activeSuppliers, value);
    }

    /// <summary>
    /// Répartition du stock par catégorie pour les graphiques
    /// </summary>
    public ObservableCollection<CategoryStock> StockByCategory
    {
        get => _stockByCategory;
        set => SetProperty(ref _stockByCategory, value);
    }

    /// <summary>
    /// Valeur totale formatée pour l'affichage
    /// </summary>
    public string FormattedTotalStockValue => TotalStockValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fr-CA"));

    /// <summary>
    /// Texte descriptif pour les produits à réapprovisionner
    /// </summary>
    public string RestockText => ProductsToRestock switch
    {
        0 => "Aucun produit à réapprovisionner",
        1 => "1 produit à réapprovisionner",
        _ => $"{ProductsToRestock} produits à réapprovisionner"
    };

    /// <summary>
    /// Texte descriptif pour les fournisseurs actifs
    /// </summary>
    public string SuppliersText => ActiveSuppliers switch
    {
        0 => "Aucun fournisseur actif",
        1 => "1 fournisseur actif",
        _ => $"{ActiveSuppliers} fournisseurs actifs"
    };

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