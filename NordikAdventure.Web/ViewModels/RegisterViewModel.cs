using System.ComponentModel.DataAnnotations;

namespace NordikAdventure.Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le nom complet est requis")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse est requise")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ville est requise")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "La province est requise")]
        public string Province { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le code postal est requis")]
        public string PostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le pays est requis")]
        public string Country { get; set; } = string.Empty;
    }
}
