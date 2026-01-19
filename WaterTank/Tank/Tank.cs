using System;
using System.Collections.Generic;
using System.Text;

namespace WaterTank.Tank
{
    internal class Tank
    {
        public double poidsavide { get; set; }
        public double capacitetotal { get; set; }
        public double niveauremplissage { get; set; }
        public int totalvolumes { get; set; }
        
        public Tank(double poidsavide, double capacitetotal, double niveauremplissage)
        {
            this.poidsavide = poidsavide;
            this.capacitetotal = capacitetotal;
            this.niveauremplissage = niveauremplissage;
            
        }
        
        public double PoidsTotal()
        {
            
            return (poidsavide + niveauremplissage) ;
            
        }

        public double  Remplir(double quantite)
        {
            double exeseau=0;
            niveauremplissage += quantite;
            //if(quantite>capacitetotal)
            {
                exeseau = niveauremplissage - capacitetotal;
                niveauremplissage = capacitetotal;


            }

            //    Console.WriteLine("le niveaau de remplissage est de :" + niveauremplissage);
            //    Console.WriteLine("l'exces d'eau est de : " + exeseau);
               return exeseau;



        }
        public double Vider()
        {
             double ancienNiveau = niveauremplissage; niveauremplissage = 0; return ancienNiveau; 
        //if(niveauremplissage > 0)
        //{

        //    niveauremplissage = 0;
        //        return niveauremplissage;
        //}
        //else
        //{
        //    return 0;
        //}

    }
        
    }
}
