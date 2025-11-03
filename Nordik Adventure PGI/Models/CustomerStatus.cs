namespace Nordik_Adventure_PGI.Models;

/// <summary>
/// Énumération des statuts possibles pour un client
/// </summary>
public enum CustomerStatus
{
    /// <summary>
    /// Client prospect (pas encore de commande)
    /// </summary>
    Prospect,
    
    /// <summary>
    /// Client actif (au moins une commande)
    /// </summary>
    Actif,
    
    /// <summary>
    /// Client fidèle (plus de 5 commandes ou 3000$ de ventes cumulées)
    /// </summary>
    Fidèle,
    
    /// <summary>
    /// Client inactif (aucune activité depuis 12 mois)
    /// </summary>
    Inactif
}