using System.ComponentModel.DataAnnotations;

namespace RestoManager_X.Models.RestosModel
{
    public class Avis
    {
        public int CodeAvis { get; set; }
        public string NomPersonne { get; set; }

        // La validation entre 1 et 5 demandée au point F.1
        [Range(1, 5)]
        public int Note { get; set; }

        public string Commentaire { get; set; }

        // Clé étrangère vers le restaurant
        public int NumResto { get; set; }

        // Propriété de navigation (Un avis concerne un restaurant)
        public virtual Restaurant LeResto { get; set; }
    }
}