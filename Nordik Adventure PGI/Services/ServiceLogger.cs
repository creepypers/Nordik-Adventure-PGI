using System;
using System.Diagnostics;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Utilitaire de logging pour les services
    /// </summary>
    public static class ServiceLogger
    {
        public static void LogInfo(string serviceName, string operation, string message)
        {
            Debug.WriteLine($"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {serviceName}.{operation}: {message}");
        }

        public static void LogError(string serviceName, string operation, string message, Exception exception = null)
        {
            Debug.WriteLine($"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {serviceName}.{operation}: {message}");
            if (exception != null)
            {
                Debug.WriteLine($"[ERROR] Exception: {exception.Message}");
                Debug.WriteLine($"[ERROR] StackTrace: {exception.StackTrace}");
            }
        }

        public static void LogWarning(string serviceName, string operation, string message)
        {
            Debug.WriteLine($"[WARNING] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {serviceName}.{operation}: {message}");
        }

        public static void LogCritical(string serviceName, string operation, string message)
        {
            Debug.WriteLine($"[CRITICAL] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {serviceName}.{operation}: {message}");
        }
    }
}