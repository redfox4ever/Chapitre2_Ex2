using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chapitre2_Ex2
{
    internal abstract class Employe
    {
        public int matricule { get; set; }
        public string nom { get; set; }
        public string prenom{ get; set; }
        public DateOnly date_de_naissance{ get; set; }
        public Employe (int matricule, string nom, string prenom, DateOnly date_de_naissance)
        {
            this.matricule = matricule;
            this.nom = nom;
            this.prenom = prenom;
            this.date_de_naissance = date_de_naissance;
        }
        public override string ToString()
        {
            return $"Matricule: {this.matricule}\n" +
                   $"Nom: {this.nom}\n" +
                   $"Prenom: {this.prenom}\n" +
                   $"Date de naissance: {this.date_de_naissance}\n" 
                   ;
        }
        public abstract Double GetSalaire();


        
    }
}
