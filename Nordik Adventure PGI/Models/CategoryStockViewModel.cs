using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// ViewModel étendu pour les données de catégorie de stock avec propriétés d'affichage
/// </summary>
public class CategoryStockViewModel : INotifyPropertyChanged
{
    private string _category = string.Empty;
    private int _totalQuantity;
    private decimal _totalValue;
    private int _productCount;
    private double _percentage;
    private Brush _categoryColor = Brushes.Gray;

    /// <summary>
    /// Nom de la catégorie
    /// </summary>
    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    /// <summary>
    /// Quantité totale pour cette catégorie
    /// </summary>
    public int TotalQuantity
    {
        get => _totalQuantity;
        set => SetProperty(ref _totalQuantity, value);
    }

    /// <summary>
    /// Valeur totale pour cette catégorie
    /// </summary>
    public decimal TotalValue
    {
        get => _totalValue;
        set => SetProperty(ref _totalValue, value);
    }

    /// <summary>
    /// Nombre de produits dans cette catégorie
    /// </summary>
    public int ProductCount
    {
        get => _productCount;
        set => SetProperty(ref _productCount, value);
    }

    /// <summary>
    /// Pourcentage de la valeur totale
    /// </summary>
    public double Percentage
    {
        get => _percentage;
        set => SetProperty(ref _percentage, value);
    }

    /// <summary>
    /// Couleur associée à cette catégorie pour l'affichage graphique
    /// </summary>
    public Brush CategoryColor
    {
        get => _categoryColor;
        set => SetProperty(ref _categoryColor, value);
    }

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