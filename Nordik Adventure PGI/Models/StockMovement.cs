using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Modèle représentant un mouvement de stock (entrée ou sortie)
/// </summary>
public class StockMovement : INotifyPropertyChanged
{
    private DateTime _date;
    private string _productSKU = string.Empty;
    private string _productName = string.Empty;
    private int _quantity;
    private MovementType _type;
    private string _reference = string.Empty;
    private string _description = string.Empty;

    /// <summary>
    /// Date et heure du mouvement
    /// </summary>
    public DateTime Date
    {
        get => _date;
        set => SetProperty(ref _date, value);
    }

    /// <summary>
    /// SKU du produit concerné par le mouvement
    /// </summary>
    public string ProductSKU
    {
        get => _productSKU;
        set => SetProperty(ref _productSKU, value);
    }

    /// <summary>
    /// Nom du produit concerné par le mouvement
    /// </summary>
    public string ProductName
    {
        get => _productName;
        set => SetProperty(ref _productName, value);
    }

    /// <summary>
    /// Quantité du mouvement (positive pour entrée, négative pour sortie dans l'affichage)
    /// </summary>
    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    /// <summary>
    /// Type de mouvement (IN ou OUT)
    /// </summary>
    public MovementType Type
    {
        get => _type;
        set => SetProperty(ref _type, value);
    }

    /// <summary>
    /// Référence du document associé (bon de commande, facture, etc.)
    /// </summary>
    public string Reference
    {
        get => _reference;
        set => SetProperty(ref _reference, value);
    }

    /// <summary>
    /// Description ou commentaire sur le mouvement
    /// </summary>
    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    /// <summary>
    /// Quantité formatée avec signe pour l'affichage
    /// </summary>
    public string FormattedQuantity => Type == MovementType.IN ? $"+{Quantity}" : $"-{Quantity}";

    /// <summary>
    /// Icône représentant le type de mouvement
    /// </summary>
    public string TypeIcon => Type == MovementType.IN ? "📥" : "📤";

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