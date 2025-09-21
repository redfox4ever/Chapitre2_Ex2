using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chapitre2_Ex2
{
    internal class Cadre : Employe
    {
        public int indice { get; set; }
        public Cadre (int matricule, string nom, string prenom, DateOnly date_de_naissance, int indice)
               : base(matricule, nom, prenom, date_de_naissance)
        {
            this.indice = indice;
        }

        public override double GetSalaire()
        {
            switch (this.indice)
            {
                case 1:
                    return 1300;
                case 2:
                    return 1500;
                case 3:
                    return 1700;
                case 4:
                    return 2000;
                default:
                    return 0;
            }
        }

        public override string ToString()
        {
            return base.ToString() + 
                   $"Salaire: {this.GetSalaire()}\n" 
                   ;
        }
 
    }
}
