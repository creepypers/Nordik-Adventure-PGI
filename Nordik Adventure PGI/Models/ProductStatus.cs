namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Énumération des statuts possibles pour un produit
/// </summary>
public enum ProductStatus
{
    /// <summary>
    /// Produit actif et disponible
    /// </summary>
    Active,
    
    /// <summary>
    /// Produit en rupture de stock
    /// </summary>
    OutOfStock,
    
    /// <summary>
    /// Produit discontinué
    /// </summary>
    Discontinued,
    
    /// <summary>
    /// Produit en attente de réapprovisionnement
    /// </summary>
    PendingRestock
}