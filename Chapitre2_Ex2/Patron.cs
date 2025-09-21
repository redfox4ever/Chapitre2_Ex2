using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chapitre2_Ex2
{
    internal class Patron : Employe
    {
        public double CA { get; set; }
        public double pourcentage { get; set; } 
        public Patron(int matricule, string nom, string prenom, DateOnly date_de_naissance, double CA, double pourcentage)
               : base(matricule, nom, prenom, date_de_naissance)
        {
            this.CA = CA;
            this.pourcentage = pourcentage;
        }
        public override double GetSalaire()
        {
            return this.CA * this.pourcentage / 100;
        }
        public override string ToString()
        {
            return base.ToString() +
                   $"Salaire: {this.GetSalaire()}\n"
                   ;
        }



    }
}
