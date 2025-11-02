using System;
using System.Text.RegularExpressions;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Utilitaire de validation pour les services
    /// </summary>
    public static class ValidationHelper
    {
        public static void ValidateNotNull(object value, string parameterName)
        {
            if (value == null)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être null.");
            }
        }

        public static void ValidateNotNullOrEmpty(string value, string parameterName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être null ou vide.");
            }
        }

        public static void ValidateNotNullOrWhiteSpace(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être null, vide ou contenir uniquement des espaces.");
            }
        }

        public static void ValidatePositiveAmount(decimal amount, string parameterName)
        {
            if (amount <= 0)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le montant '{parameterName}' doit être positif. Valeur reçue: {amount}");
            }
        }

        public static void ValidateNonNegativeAmount(decimal amount, string parameterName)
        {
            if (amount < 0)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le montant '{parameterName}' ne peut pas être négatif. Valeur reçue: {amount}");
            }
        }

        public static void ValidateEmail(string email, string parameterName)
        {
            if (!string.IsNullOrEmpty(email))
            {
                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!emailRegex.IsMatch(email))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"L'email '{parameterName}' n'est pas dans un format valide: {email}");
                }
            }
        }

        public static void ValidateDateRange(DateTime startDate, DateTime endDate, string parameterName)
        {
            if (startDate > endDate)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"La date de début ne peut pas être postérieure à la date de fin pour '{parameterName}'. Début: {startDate}, Fin: {endDate}");
            }
        }

        public static void ValidatePhoneNumber(string phoneNumber, string parameterName)
        {
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                var phoneRegex = new Regex(@"^[\d\s\-\+\(\)\.]+$");
                if (!phoneRegex.IsMatch(phoneNumber) || phoneNumber.Length < 10)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"Le numéro de téléphone '{parameterName}' n'est pas dans un format valide: {phoneNumber}");
                }
            }
        }
    }
}