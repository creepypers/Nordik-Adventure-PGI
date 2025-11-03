using System.Collections.Generic;
using System.Linq;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Résultat de validation avec liste des erreurs
    /// </summary>
    public class ValidationResult
    {
        private readonly List<string> _errors = new();

        /// <summary>
        /// Indique si la validation est réussie (aucune erreur)
        /// </summary>
        public bool IsValid => !_errors.Any();

        /// <summary>
        /// Liste des erreurs de validation
        /// </summary>
        public IReadOnlyList<string> Errors => _errors.AsReadOnly();

        /// <summary>
        /// Nombre d'erreurs de validation
        /// </summary>
        public int ErrorCount => _errors.Count;

        /// <summary>
        /// Ajoute une erreur de validation
        /// </summary>
        /// <param name="error">Message d'erreur</param>
        public void AddError(string error)
        {
            if (!string.IsNullOrWhiteSpace(error))
            {
                _errors.Add(error);
            }
        }

        /// <summary>
        /// Ajoute plusieurs erreurs de validation
        /// </summary>
        /// <param name="errors">Liste des messages d'erreur</param>
        public void AddErrors(IEnumerable<string> errors)
        {
            if (errors != null)
            {
                foreach (var error in errors.Where(e => !string.IsNullOrWhiteSpace(e)))
                {
                    _errors.Add(error);
                }
            }
        }

        /// <summary>
        /// Combine ce résultat avec un autre résultat de validation
        /// </summary>
        /// <param name="other">Autre résultat de validation</param>
        public void Combine(ValidationResult other)
        {
            if (other != null)
            {
                AddErrors(other.Errors);
            }
        }

        /// <summary>
        /// Obtient le premier message d'erreur ou null si aucune erreur
        /// </summary>
        public string? FirstError => _errors.FirstOrDefault();

        /// <summary>
        /// Obtient tous les messages d'erreur concaténés
        /// </summary>
        public string AllErrors => string.Join("; ", _errors);
    }
}