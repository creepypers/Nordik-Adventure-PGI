using System;
using System.Text.RegularExpressions;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Utilitaires de validation pour les services
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Valide qu'un objet n'est pas null
        /// </summary>
        /// <param name="value">Valeur à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la valeur est null</exception>
        public static void ValidateNotNull(object? value, string parameterName)
        {
            if (value == null)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être null.");
            }
        }

        /// <summary>
        /// Valide qu'une chaîne n'est pas null ou vide
        /// </summary>
        /// <param name="value">Valeur à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la valeur est null ou vide</exception>
        public static void ValidateNotNullOrWhiteSpace(string? value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être null ou vide.");
            }
        }

        /// <summary>
        /// Valide qu'un montant est positif
        /// </summary>
        /// <param name="amount">Montant à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si le montant est négatif</exception>
        public static void ValidatePositiveAmount(decimal amount, string parameterName)
        {
            if (amount < 0)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' doit être positif. Valeur reçue: {amount}");
            }
        }

        /// <summary>
        /// Valide qu'un montant est non négatif
        /// </summary>
        /// <param name="amount">Montant à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si le montant est négatif</exception>
        public static void ValidateNonNegativeAmount(decimal amount, string parameterName)
        {
            if (amount < 0)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être négatif. Valeur reçue: {amount}");
            }
        }

        /// <summary>
        /// Valide qu'une quantité est positive
        /// </summary>
        /// <param name="quantity">Quantité à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la quantité est négative ou zéro</exception>
        public static void ValidatePositiveQuantity(int quantity, string parameterName)
        {
            if (quantity <= 0)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' doit être positif. Valeur reçue: {quantity}");
            }
        }

        /// <summary>
        /// Valide qu'une quantité est non négative
        /// </summary>
        /// <param name="quantity">Quantité à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la quantité est négative</exception>
        public static void ValidateNonNegativeQuantity(int quantity, string parameterName)
        {
            if (quantity < 0)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être négatif. Valeur reçue: {quantity}");
            }
        }

        /// <summary>
        /// Valide le format d'une adresse email
        /// </summary>
        /// <param name="email">Email à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si le format de l'email est invalide</exception>
        public static void ValidateEmail(string email, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être vide.");
            }

            var emailRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", RegexOptions.IgnoreCase);
            if (!emailRegex.IsMatch(email))
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le format de l'email '{email}' n'est pas valide.");
            }
        }

        /// <summary>
        /// Valide le format d'un numéro de téléphone
        /// </summary>
        /// <param name="phoneNumber">Numéro de téléphone à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si le format du téléphone est invalide</exception>
        public static void ValidatePhoneNumber(string phoneNumber, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' ne peut pas être vide.");
            }

            // Format accepté: (XXX) XXX-XXXX ou XXX-XXX-XXXX ou XXXXXXXXXX
            var phoneRegex = new Regex(@"^(\(\d{3}\)\s?|\d{3}[-.]?)\d{3}[-.]?\d{4}$");
            if (!phoneRegex.IsMatch(phoneNumber))
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le format du numéro de téléphone '{phoneNumber}' n'est pas valide.");
            }
        }

        /// <summary>
        /// Valide qu'une plage de dates est cohérente
        /// </summary>
        /// <param name="startDate">Date de début</param>
        /// <param name="endDate">Date de fin</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la plage de dates est invalide</exception>
        public static void ValidateDateRange(DateTime startDate, DateTime endDate, string parameterName)
        {
            if (startDate > endDate)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"La date de début ({startDate:yyyy-MM-dd}) ne peut pas être postérieure à la date de fin ({endDate:yyyy-MM-dd}) pour '{parameterName}'.");
            }
        }

        /// <summary>
        /// Valide qu'une date n'est pas dans le futur
        /// </summary>
        /// <param name="date">Date à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la date est dans le futur</exception>
        public static void ValidateNotFutureDate(DateTime date, string parameterName)
        {
            if (date.Date > DateTime.Now.Date)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"La date '{date:yyyy-MM-dd}' ne peut pas être dans le futur pour '{parameterName}'.");
            }
        }

        /// <summary>
        /// Valide qu'un pourcentage est dans une plage valide
        /// </summary>
        /// <param name="percentage">Pourcentage à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <param name="minValue">Valeur minimale (défaut: 0)</param>
        /// <param name="maxValue">Valeur maximale (défaut: 100)</param>
        /// <exception cref="ServiceException">Si le pourcentage est hors plage</exception>
        public static void ValidatePercentage(decimal percentage, string parameterName, decimal minValue = 0, decimal maxValue = 100)
        {
            if (percentage < minValue || percentage > maxValue)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le pourcentage '{percentage}' pour '{parameterName}' doit être entre {minValue} et {maxValue}.");
            }
        }

        /// <summary>
        /// Valide qu'une chaîne n'est pas null ou vide (alias pour ValidateNotNullOrWhiteSpace)
        /// </summary>
        /// <param name="value">Valeur à valider</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la valeur est null ou vide</exception>
        public static void ValidateNotNullOrEmpty(string? value, string parameterName)
        {
            ValidateNotNullOrWhiteSpace(value, parameterName);
        }

        /// <summary>
        /// Valide qu'une valeur est dans une plage donnée
        /// </summary>
        /// <param name="value">Valeur à valider</param>
        /// <param name="minValue">Valeur minimale (inclusive)</param>
        /// <param name="maxValue">Valeur maximale (inclusive)</param>
        /// <param name="parameterName">Nom du paramètre</param>
        /// <exception cref="ServiceException">Si la valeur est hors plage</exception>
        public static void ValidateRange(int value, int minValue, int maxValue, string parameterName)
        {
            if (value < minValue || value > maxValue)
            {
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    $"Le paramètre '{parameterName}' doit être entre {minValue} et {maxValue}. Valeur reçue: {value}");
            }
        }

        /// <summary>
        /// Valide qu'une plage de dates est cohérente (surcharge sans paramètre de nom)
        /// </summary>
        /// <param name="startDate">Date de début</param>
        /// <param name="endDate">Date de fin</param>
        /// <exception cref="ServiceException">Si la plage de dates est invalide</exception>
        public static void ValidateDateRange(DateTime startDate, DateTime endDate)
        {
            ValidateDateRange(startDate, endDate, "dateRange");
        }
    }
}