using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models.HotellerieModel
{
    public class Appreciation
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la personne est obligatoire.")]
        [Display(Name = "Nom Personne")]
        public string NomPers { get; set; }

        [Required(ErrorMessage = "Le commentaire ne peut pas être vide.")]
        [DataType(DataType.MultilineText)]
        public string Commentaire { get; set; }

        // Clé étrangère vers la table Hotel
        public int HotelId { get; set; }

        // Propriété de navigation (optionnelle mais recommandée en Entity Framework)
        [ForeignKey("HotelId")]
        public virtual Hotel? Hotel { get; set; }
        [Required(ErrorMessage = "La note est obligatoire.")]
        [Range(1, 10, ErrorMessage = "La note doit être comprise entre 1 et 10.")]
        public int Note { get; set; }
    }
}
