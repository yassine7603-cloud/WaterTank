using System.Linq;
using System.Threading.Tasks;
using WaterTank.Tank;



Tank Tank1 = new Tank(900.0, 500.0, 350.0);
Tank Tank2 = new Tank(1200.0, 650.0, 150.0);
Tank Tank3 = new Tank(750.0, 360.0, 0.0);
Tank Tank4 = new Tank(500.0, 250.0, 0.0);

List<Tank> tanks = new List<Tank>
{
  Tank1,Tank2,Tank3,Tank4
};

//Console.WriteLine(Tank1.PoidsTotal());
////Console.WriteLine(Tank2.Remplir(1500.0,1200.0));
//Tank2.Remplir(1200.0);
//Console.WriteLine(Tank3.Vider());
IEnumerable<double> listepoidsavide = tanks
    .Select(tanks => tanks.poidsavide);

IEnumerable<double> listepoids = tanks
    .Select(tanks => tanks.niveauremplissage);

IEnumerable<double> listecapacite = tanks
    .Select(tanks => tanks.capacitetotal);


//double Totalvolume = tanks.;
//Console.WriteLine(Totalvolume);

int choix = -1;
while(choix!=0)
{
    Console.WriteLine("Choisissez un tank : (de 0 a 3)");
    int numerotank = int.Parse(Console.ReadLine());
    Tank t = tanks[numerotank];
    Console.WriteLine("\n========= MENU TANK =========");
    Console.WriteLine("1 - Afficher les informations du reservoir");
    Console.WriteLine("2 - Afficher le poids total");
    Console.WriteLine("3 - Remplir le reservoir");
    Console.WriteLine("4 - Vider le reservoir");
    Console.WriteLine("Votre choix: ");

    choix = int.Parse(Console.ReadLine());
    Console.WriteLine();
    switch(choix)
    {
        case 1:
            Console.WriteLine("Poids a vide : " + t.poidsavide);
            Console.WriteLine("Capacite totale : " + t.capacitetotal);
            Console.WriteLine("Niveau de remplissage : " + t.niveauremplissage);
            break;

        case 2:

            Console.WriteLine("Poids total : " + t.PoidsTotal());
            
            break;
                    
        case 3:
            Console.Write("Quantité d'eau à ajouter : "); double qte = double.Parse(Console.ReadLine());
            double excedent = t.Remplir(qte);
            Console.WriteLine("Niveau final : " + t.niveauremplissage);
            Console.WriteLine("Exces : " + excedent);
            break;

        case 4:
            Console.WriteLine("Quantité vidée" + t.Vider());
            break;

    }
}
