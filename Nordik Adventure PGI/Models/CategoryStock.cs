using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Modèle représentant le stock par catégorie pour les graphiques
/// </summary>
public class CategoryStock : INotifyPropertyChanged
{
    private string _category = string.Empty;
    private int _totalQuantity;
    private decimal _totalValue;
    private int _productCount;

    /// <summary>
    /// Nom de la catégorie
    /// </summary>
    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    /// <summary>
    /// Quantité totale de produits dans cette catégorie
    /// </summary>
    public int TotalQuantity
    {
        get => _totalQuantity;
        set => SetProperty(ref _totalQuantity, value);
    }

    /// <summary>
    /// Valeur totale du stock dans cette catégorie
    /// </summary>
    public decimal TotalValue
    {
        get => _totalValue;
        set => SetProperty(ref _totalValue, value);
    }

    /// <summary>
    /// Nombre de produits différents dans cette catégorie
    /// </summary>
    public int ProductCount
    {
        get => _productCount;
        set => SetProperty(ref _productCount, value);
    }

    /// <summary>
    /// Pourcentage de la valeur totale (calculé par le ViewModel)
    /// </summary>
    public double Percentage { get; set; }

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