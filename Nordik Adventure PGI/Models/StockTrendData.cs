using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Modèle pour les données de tendance des stocks dans le temps
/// </summary>
public class StockTrendData : INotifyPropertyChanged
{
    private DateTime _date;
    private decimal _totalValue;
    private int _totalQuantity;
    private string _period = string.Empty;

    /// <summary>
    /// Date de la mesure
    /// </summary>
    public DateTime Date
    {
        get => _date;
        set => SetProperty(ref _date, value);
    }

    /// <summary>
    /// Valeur totale du stock à cette date
    /// </summary>
    public decimal TotalValue
    {
        get => _totalValue;
        set => SetProperty(ref _totalValue, value);
    }

    /// <summary>
    /// Quantité totale du stock à cette date
    /// </summary>
    public int TotalQuantity
    {
        get => _totalQuantity;
        set => SetProperty(ref _totalQuantity, value);
    }

    /// <summary>
    /// Période formatée (ex: "Jan 2024")
    /// </summary>
    public string Period
    {
        get => _period;
        set => SetProperty(ref _period, value);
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