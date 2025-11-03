using System;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Exception personnalisée pour les erreurs de service avec codes d'erreur standardisés
    /// </summary>
    public class ServiceException : Exception
    {
        public string ErrorCode { get; }

        public ServiceException(string errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }

        public ServiceException(string errorCode, string message, Exception innerException) : base(message, innerException)
        {
            ErrorCode = errorCode;
        }

        // Codes d'erreur standardisés
        public static class ErrorCodes
        {
            public const string VALIDATION_ERROR = "VALIDATION_ERROR";
            public const string NOT_FOUND = "NOT_FOUND";
            public const string DUPLICATE_KEY = "DUPLICATE_KEY";
            public const string INSUFFICIENT_STOCK = "INSUFFICIENT_STOCK";
            public const string BUSINESS_RULE_VIOLATION = "BUSINESS_RULE_VIOLATION";
            public const string INVALID_OPERATION = "INVALID_OPERATION";
            public const string DATA_INTEGRITY_ERROR = "DATA_INTEGRITY_ERROR";
            public const string CALCULATION_ERROR = "CALCULATION_ERROR";
            public const string REPORT_GENERATION_ERROR = "REPORT_GENERATION_ERROR";
        }
    }
}