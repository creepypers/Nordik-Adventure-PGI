using System;
using Nordik_Adventure_PGI.Services;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Test de la gestion des statuts clients...\n");
            
            // Exécuter la démonstration complète
            CustomerStatusManagementDemo.RunDemo();
            
            // Test d'intégration avec les ventes
            CustomerStatusManagementDemo.TestSaleStatusIntegration();
            
            Console.WriteLine("\nTest terminé avec succès!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors du test: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
}