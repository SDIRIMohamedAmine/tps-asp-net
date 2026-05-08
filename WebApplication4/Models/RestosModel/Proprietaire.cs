using RestoManager_X.Models.RestosModel;
using System.Collections.Generic;

namespace WebApplication4.Models.RestosModel
{
    public class Proprietaire
    {
        // Attributs de base
        public int Numero { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string Gsm { get; set; }

        // Propriété de navigation (Un propriétaire possède plusieurs restaurants)
        public virtual ICollection<Restaurant>? LesRestos { get; set; }
    }
}