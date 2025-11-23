using System;
using System.Windows;

namespace Nordik_Adventure_PGI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Gestion globale des exceptions non gérées
            AppDomain.CurrentDomain.UnhandledException += (s, args) =>
            {
                var ex = args.ExceptionObject as Exception;
                MessageBox.Show($"Erreur fatale:\n{ex?.Message}\n\n{ex?.StackTrace}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            };
            
            DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show($"Erreur d'interface:\n{args.Exception.Message}\n\n{args.Exception.StackTrace}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };

            // Initialisation de la base de données
            try
            {
                using (var context = new Nordik_Adventure_PGI.Data.NordikContext())
                {
                    Nordik_Adventure_PGI.Data.DbInitializer.Initialize(context);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'initialisation de la base de données:\n{ex.Message}", 
                    "Erreur de démarrage", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
