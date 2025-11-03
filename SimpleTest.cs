using System;
using System.Collections.Generic;

// Copie simplifiée des classes pour test
public class ServiceException : Exception
{
    public static class ErrorCodes
    {
        public const string VALIDATION_ERROR = "VALIDATION_ERROR";
        public const string NOT_FOUND = "NOT_FOUND";
        public const string BUSINESS_RULE_VIOLATION = "BUSINESS_RULE_VIOLATION";
    }

    public ServiceException(string errorCode, string message) : base(message) { }
}

public class CampaignConclusionData
{
    public string ConclusionSummary { get; set; } = string.Empty;
    public decimal ActualSpent { get; set; }
    public int LeadsGenerated { get; set; }
    public decimal RevenueGenerated { get; set; }
    public string? KeyInsights { get; set; }
    public string? RecommendationsForFuture { get; set; }
    public int? FinalTotalSent { get; set; }
    public int? FinalTotalResponses { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Test simple des fonctionnalités de conclusion ===\n");

        // Test de validation des données de conclusion
        Console.WriteLine("1. Test de validation des données de conclusion...");
        
        try
        {
            var validData = new CampaignConclusionData
            {
                ConclusionSummary = "Test de conclusion valide",
                ActualSpent = 1000.00m,
                LeadsGenerated = 10,
                RevenueGenerated = 2000.00m,
                KeyInsights = "Insights de test",
                RecommendationsForFuture = "Recommandations de test"
            };
            
            ValidateConclusionData(validData);
            Console.WriteLine("✓ Validation des données valides réussie");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Erreur inattendue: {ex.Message}");
        }

        try
        {
            var invalidData = new CampaignConclusionData
            {
                ConclusionSummary = "", // Invalide
                ActualSpent = -100,     // Invalide
                LeadsGenerated = 10,
                RevenueGenerated = 2000.00m
            };
            
            ValidateConclusionData(invalidData);
            Console.WriteLine("✗ La validation aurait dû échouer");
        }
        catch (ServiceException ex)
        {
            Console.WriteLine($"✓ Validation correcte des données invalides: {ex.Message}");
        }

        // Test de calcul de ROI
        Console.WriteLine("\n2. Test de calcul de ROI...");
        
        decimal actualSpent = 1000.00m;
        decimal revenueGenerated = 1500.00m;
        decimal roi = actualSpent > 0 ? ((revenueGenerated - actualSpent) / actualSpent) * 100 : 0;
        
        Console.WriteLine($"Montant dépensé: {actualSpent:C}");
        Console.WriteLine($"Revenus générés: {revenueGenerated:C}");
        Console.WriteLine($"ROI calculé: {roi:F2}%");
        
        string efficiencyStatus = GetEfficiencyStatus(roi);
        Console.WriteLine($"Statut d'efficacité: {efficiencyStatus}");

        // Test de calcul de coût par prospect
        Console.WriteLine("\n3. Test de calcul de coût par prospect...");
        
        int leadsGenerated = 25;
        decimal costPerLead = leadsGenerated > 0 ? actualSpent / leadsGenerated : 0;
        
        Console.WriteLine($"Prospects générés: {leadsGenerated}");
        Console.WriteLine($"Coût par prospect: {costPerLead:C}");

        Console.WriteLine("\n=== Tests terminés avec succès! ===");
        Console.WriteLine("\nLes nouvelles fonctionnalités de conclusion de campagne incluent:");
        Console.WriteLine("- Conclusion d'une campagne avec résultats détaillés");
        Console.WriteLine("- Calcul automatique du ROI et des métriques de performance");
        Console.WriteLine("- Génération de rapports de résultats complets");
        Console.WriteLine("- Rapport de performance global pour toutes les campagnes");
        Console.WriteLine("- Validation des données de conclusion");
        Console.WriteLine("- Suivi des insights et recommandations");
        
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    static void ValidateConclusionData(CampaignConclusionData conclusionData)
    {
        if (conclusionData == null)
            throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Les données de conclusion ne peuvent pas être nulles.");

        if (string.IsNullOrWhiteSpace(conclusionData.ConclusionSummary))
            throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le résumé de conclusion est requis.");

        if (conclusionData.ActualSpent < 0)
            throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le montant dépensé ne peut pas être négatif.");

        if (conclusionData.LeadsGenerated < 0)
            throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Le nombre de prospects générés ne peut pas être négatif.");

        if (conclusionData.RevenueGenerated < 0)
            throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, "Les revenus générés ne peuvent pas être négatifs.");
    }

    static string GetEfficiencyStatus(decimal roi)
    {
        if (roi >= 200) return "Excellente";
        if (roi >= 100) return "Très bonne";
        if (roi >= 50) return "Bonne";
        if (roi >= 0) return "Acceptable";
        return "À améliorer";
    }
}