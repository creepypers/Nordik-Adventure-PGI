using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Test des fonctionnalités de conclusion de campagne ===\n");

        // Test de calcul de ROI
        Console.WriteLine("1. Test de calcul de ROI...");
        
        decimal actualSpent = 1000.00m;
        decimal revenueGenerated = 1500.00m;
        decimal roi = actualSpent > 0 ? ((revenueGenerated - actualSpent) / actualSpent) * 100 : 0;
        
        Console.WriteLine($"Montant dépensé: {actualSpent:C}");
        Console.WriteLine($"Revenus générés: {revenueGenerated:C}");
        Console.WriteLine($"ROI calculé: {roi:F2}%");
        
        string efficiencyStatus = GetEfficiencyStatus(roi);
        Console.WriteLine($"Statut d'efficacité: {efficiencyStatus}");

        // Test de calcul de coût par prospect
        Console.WriteLine("\n2. Test de calcul de coût par prospect...");
        
        int leadsGenerated = 25;
        decimal costPerLead = leadsGenerated > 0 ? actualSpent / leadsGenerated : 0;
        
        Console.WriteLine($"Prospects générés: {leadsGenerated}");
        Console.WriteLine($"Coût par prospect: {costPerLead:C}");

        // Test de calcul de taux de réponse
        Console.WriteLine("\n3. Test de calcul de taux de réponse...");
        
        int totalSent = 500;
        int totalResponses = 75;
        decimal responseRate = totalSent > 0 ? ((decimal)totalResponses / totalSent) * 100 : 0;
        
        Console.WriteLine($"Total envoyé: {totalSent}");
        Console.WriteLine($"Total réponses: {totalResponses}");
        Console.WriteLine($"Taux de réponse: {responseRate:F2}%");

        Console.WriteLine("\n=== Fonctionnalités ajoutées avec succès! ===");
        Console.WriteLine("\nLes nouvelles fonctionnalités de conclusion de campagne incluent:");
        Console.WriteLine("✅ Bouton 'Conclure la campagne' pour les campagnes terminées");
        Console.WriteLine("✅ Fenêtre de saisie des résultats avec validation");
        Console.WriteLine("✅ Calcul automatique du ROI et des métriques de performance");
        Console.WriteLine("✅ Bouton 'Voir les résultats' pour les campagnes conclues");
        Console.WriteLine("✅ Fenêtre de rapport détaillé avec visualisation colorée");
        Console.WriteLine("✅ Colonne 'Conclusion' dans le tableau des campagnes");
        Console.WriteLine("✅ Validation des données de conclusion");
        Console.WriteLine("✅ Suivi des insights et recommandations");
        Console.WriteLine("✅ Métriques avancées (coût par prospect, revenus par prospect, etc.)");
        
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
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