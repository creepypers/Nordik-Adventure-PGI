using System;
using System.Collections.Generic;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Rapport d'exécution des tâches d'automatisation CRM
    /// </summary>
    public class CrmAutomationReport
    {
        /// <summary>
        /// Date d'exécution du rapport
        /// </summary>
        public DateTime ExecutionDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Nombre de clients détectés comme inactifs
        /// </summary>
        public int InactiveCustomersDetected { get; set; }

        /// <summary>
        /// Liste des noms des clients détectés comme inactifs
        /// </summary>
        public List<string> InactiveCustomers { get; set; } = new();

        /// <summary>
        /// Nombre d'alertes générées pour ratings faibles
        /// </summary>
        public int LowRatingAlertsGenerated { get; set; }

        /// <summary>
        /// Liste des alertes générées pour ratings faibles
        /// </summary>
        public List<CrmAlert> LowRatingAlerts { get; set; } = new();

        /// <summary>
        /// Nombre d'emails de bienvenue envoyés
        /// </summary>
        public int WelcomeEmailsSent { get; set; }

        /// <summary>
        /// Nombre d'échecs d'envoi d'email
        /// </summary>
        public int EmailFailures { get; set; }

        /// <summary>
        /// Durée d'exécution des tâches d'automatisation
        /// </summary>
        public TimeSpan ExecutionDuration { get; set; }

        /// <summary>
        /// Indique si l'exécution s'est déroulée sans erreur
        /// </summary>
        public bool IsSuccessful => EmailFailures == 0;

        /// <summary>
        /// Nombre total d'actions automatiques effectuées
        /// </summary>
        public int TotalActionsPerformed => InactiveCustomersDetected + LowRatingAlertsGenerated + WelcomeEmailsSent;

        /// <summary>
        /// Résumé textuel du rapport
        /// </summary>
        public string Summary => $"Automatisation CRM exécutée le {ExecutionDate:dd/MM/yyyy à HH:mm}: " +
                                $"{TotalActionsPerformed} action(s) effectuée(s) " +
                                $"({InactiveCustomersDetected} client(s) inactif(s), " +
                                $"{LowRatingAlertsGenerated} alerte(s) rating faible, " +
                                $"{WelcomeEmailsSent} email(s) de bienvenue)";
    }

    /// <summary>
    /// Statistiques globales d'automatisation CRM
    /// </summary>
    public class CrmAutomationStatistics
    {
        /// <summary>
        /// Nombre total d'alertes générées
        /// </summary>
        public int TotalAlertsGenerated { get; set; }

        /// <summary>
        /// Nombre d'alertes actives (non résolues)
        /// </summary>
        public int ActiveAlerts { get; set; }

        /// <summary>
        /// Nombre d'alertes résolues
        /// </summary>
        public int ResolvedAlerts { get; set; }

        /// <summary>
        /// Nombre d'alertes pour ratings faibles
        /// </summary>
        public int LowRatingAlerts { get; set; }

        /// <summary>
        /// Nombre d'alertes d'inactivité
        /// </summary>
        public int InactivityAlerts { get; set; }

        /// <summary>
        /// Nombre total d'emails envoyés
        /// </summary>
        public int TotalEmailsSent { get; set; }

        /// <summary>
        /// Nombre d'emails de bienvenue envoyés
        /// </summary>
        public int WelcomeEmailsSent { get; set; }

        /// <summary>
        /// Nombre d'échecs d'envoi d'email
        /// </summary>
        public int EmailFailures { get; set; }

        /// <summary>
        /// Date de la dernière exécution d'automatisation
        /// </summary>
        public DateTime LastAutomationRun { get; set; }

        /// <summary>
        /// Taux de résolution des alertes
        /// </summary>
        public decimal AlertResolutionRate => TotalAlertsGenerated > 0 ? 
            Math.Round((decimal)ResolvedAlerts / TotalAlertsGenerated * 100, 2) : 0;

        /// <summary>
        /// Taux de succès d'envoi d'emails
        /// </summary>
        public decimal EmailSuccessRate => TotalEmailsSent + EmailFailures > 0 ? 
            Math.Round((decimal)TotalEmailsSent / (TotalEmailsSent + EmailFailures) * 100, 2) : 0;

        /// <summary>
        /// Indique si le système d'automatisation fonctionne correctement
        /// </summary>
        public bool IsHealthy => EmailSuccessRate >= 95 && AlertResolutionRate >= 80;
    }
}