using WebApplication4.Models.RestosModel;

namespace RestoManager_X.Models.RestosModel
{
    public class Restaurant
    {
        // Attributs de base
        public int CodeResto { get; set; }
        public string NomResto { get; set; }
        public string Specialite { get; set; }
        public string Ville { get; set; }
        public string Tel { get; set; }

        // Clé étrangère
        public int NumProp { get; set; }

        // Propriété de navigation (Un restaurant appartient à un seul propriétaire)
        public virtual Proprietaire? LeProprio{ get; set; }
        public virtual ICollection<Avis>? LesAvis { get; set; }
    }
}