namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Énumération des statuts possibles pour un produit
/// </summary>
public enum ProductStatus
{
    /// <summary>
    /// Produit actif et disponible
    /// </summary>
    Actif,
    
    /// <summary>
    /// Produit inactif (temporairement indisponible)
    /// </summary>
    Inactif,
    
    /// <summary>
    /// Produit discontinué (définitivement retiré)
    /// </summary>
    Discontinué
}