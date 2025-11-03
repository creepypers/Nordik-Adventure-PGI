namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Type de mouvement de stock
/// </summary>
public enum MovementType
{
    /// <summary>
    /// Entrée de stock (réception, retour client, etc.)
    /// </summary>
    IN,
    
    /// <summary>
    /// Sortie de stock (vente, perte, etc.)
    /// </summary>
    OUT,
    
    /// <summary>
    /// Ajustement de stock (correction d'inventaire)
    /// </summary>
    Adjustment
}