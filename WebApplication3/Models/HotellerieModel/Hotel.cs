using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.HotellerieModel
{
        public class Hotel
        {
            [Key]
            public int Id { get; set; }

            [Required(ErrorMessage = "Le nom de l'hôtel est obligatoire.")]
            [StringLength(20, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 20 caractères.")]
            public string Nom { get; set; }

            [Range(1, 5, ErrorMessage = "Le nombre d'étoiles doit être compris entre 1 et 5.")]
            public int Etoiles { get; set; }

            [Required(ErrorMessage = "La ville est un champ obligatoire.")]
            public string Ville { get; set; }

            [Required(ErrorMessage = "Le site web est obligatoire.")]
            [Url(ErrorMessage = "Veuillez entrer une URL valide (ex: https://www.google.com).")]
            [Display(Name = "Site Web")]
            public string SiteWeb { get; set; }
            [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
            [Phone(ErrorMessage = "Format de téléphone invalide.")]
            [Display(Name = "Téléphone")]
            public string Tel { get; set; }
        public virtual ICollection<Appreciation>? Appreciations { get; set; }
        [Required(ErrorMessage = "Le pays est obligatoire.")]
        public string Pays { get; set; }
    }
    }

