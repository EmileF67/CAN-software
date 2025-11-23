using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    struct Pair<T1, T2>
    {
        // Pair permet de faire un couple de valeur comme (a,b) en python mais modifiable
        // permet de soit retoouruner la valeur (get) 
        // ou modifier la valeur (set)
        public T1 First { get; set; } 
        public T2 Second { get; set; }

        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }
    }


    struct Reservation
    {
        public string nom;
        public int id; // id de la ligne de bateau utilisée 
        public DateTime date;
        public string heure;
        public DateTime heureValid; // permet la récupération de l'heure actuel avec heureValid = DateTime.Now
        public Passagers[] pass;
        public Vehicules[] vehi;

        public Reservation(string nm ,int ide ,DateTime dt ,string he ,DateTime hV, int nbPassager, int nbvehi)
        {

            //decla
            string name = "", pname = "", typeVehi = "";
            int age = 0, choix = 0, qteVehi = 0;
            Passagers passager;
            Vehicules vehiRes;

            nom = nm;
            id = ide;
            date = dt;
            heure = he;
            heureValid = hV;
            pass = new Passagers[nbPassager];
            vehi = new Vehicules[nbvehi];

            //remplissage tu tableau des passagers
            for(int i = 0;i<nbPassager;i++){
                Console.WriteLine("Veuillez insérer le nom de la personne : ");
                name = Console.ReadLine();
                Console.WriteLine("Veuillez insérer le prénom de la personne : ");
                pname = Console.ReadLine();
                Console.WriteLine("Veuillez insérer l'age de la personne : ");
                age = int.Parse(Console.ReadLine());
                passager = new Passagers(name,pname,age);
                pass[i] = passager;
            }

            for(int j = 0;j<nbvehi;j++){
                Console.WriteLine("Veuillez sélectionner le type de véhicules : \n 1) trotinettes \n 2) vélo \n 3) voiture citadine \n 4) voiture familiale \n 5) quatre quatre \n Votre choix --> ");
                choix = int.Parse(Console.ReadLine());

                switch(choix)
                {
                    case 1:
                    typeVehi = "trot";
                    break;

                    case 2:
                    typeVehi = "velo";
                    break;

                    case 3:
                    typeVehi = "voit";
                    break;

                    case 4:
                    typeVehi = "voitfa";
                    break;

                    case 5:
                    typeVehi = "cat4";
                    break;

                }

                Console.WriteLine("Combien de ce véhicule voulez-vous apporter avec vous ? : ");
                qteVehi = int.Parse(Console.ReadLine());

                vehiRes = new Vehicules(typeVehi,qteVehi);

                vehi[j] = vehiRes;
            }
            
        }

        public struct Passagers
        {
            public string nom;
            public string prenom;
            public string code;

            public Passagers(string nm, string pn, int age)
            {
                nom = nm;
                prenom = pn;
                
                if(age >= 25)
                {
                    code = "adu26p";
                }else{
                    if(age < 25 && age > 17){
                        code = "je1825";
                    }else{
                        if(age < 18 && age > 3){
                            code = "enf417";
                        }else{
                            code = "bebe";
                        }
                    }
                }
            }
        }

        public struct Vehicules
        {

            public string type;
            public int qte;

            public Vehicules(string tp, int qt)
            {

                type = tp;
                qte = qt;
            }
        }
    }


    static void Main()
    {
        // les jours spéciaux sont les horraires en gris foncer sur le pdf

        //decla
        int nbVehi = 0, nbPass = 0;  //choixTrajet = 0
        bool estFaux = true;
        string trajet = "";
        // ici choix de List au cas ou j'ai besoin de tester si une valeur est présente dedans car plus simple via des List
        List<int> spe = new List<int>{1,2,9,11,16,23,30}; 
        List<string> glHorraireB = new List<string>{"06:50","09:30","12:30","15:00","17:30"}; 
        List<string> glHorraireS = new List<string>{"08:30","11:00","15:45","18:15"};
        List<string> lgHorraireB = new List<string>{"08:05","11:00","13:45","16:15","18:45"};
        List<string> lgHorraireS = new List<string>{"09:45","12:15","17:00","19:30"};
        // Stockage des horraires pout les jours G pour Groix, L pour Lorient, P pour Le Palais et Q pour Quiberon
        Dictionary<int, List<string>> dictLG = new Dictionary<int, List<string>>();
        Dictionary<int, List<string>> dictGL = new Dictionary<int, List<string>>();
        //Dictionary<int, string[]> dictQP = new Dictionary<int, string[]>();
        //Dictionary<int, string[]> dictPQ = new Dictionary<int, string[]>();

        //remplissage du dictionnaire dictLG
        dictLG = RempLG(spe,lgHorraireB,lgHorraireS);
        //remplissage du dictionnaire dictGL
        dictGL = RempLG(spe,glHorraireB,glHorraireS);

        //affichage de ces 2 tableaux
        //affiche(dictGL);
        //affiche(dictLG);
        
        //demande pour le trajet
        Console.WriteLine("Pour quel trajet voulez-vous réserver ? ");
        Console.WriteLine("1 pour Lorient – Groix (id 1) ");
        Console.WriteLine("2 pour Groix – Lorient (id 2) ");
        Console.WriteLine("3 pour Quiberon – Le Palais (id 3) ");
        Console.WriteLine("4 pour Le Palais – Quiberon (id 4) ");

        //test si la reponse est valide
        do
        {
            Console.Write("Votre réponse --> ");
            trajet = Console.ReadLine();
            if(trajet == "1" || trajet == "2" || trajet == "3" || trajet == "4")
            {
                estFaux = false;
            }else{
                Console.WriteLine();
                Console.WriteLine("La réponse que vous avez entrez n'est pas valide veuillez recommencer !");
            }
        }while(estFaux);

        Console.WriteLine("Combien il y a de passager(s) ? : ");
        nbPass = int.Parse(Console.ReadLine());

        Console.WriteLine("Combien de véhicule allez-vous emener ? : ");
        nbVehi = int.Parse(Console.ReadLine());


        //Selection du trajet
        switch(trajet)
        {
            case "1":
            
            break;

            case "2":
            break;

            case "3":
            break;

            case "4":
            break;
        }





    }

    static Dictionary<int, List<string>> RempLG(List<int> spe, List<string> lghorraireB, List<string> lghorraireS)
    {

        //decla
        Dictionary<int, List<string>> dictLG = new Dictionary<int, List<string>>();
        
        //remplissage du dictionnaire avec i pour el jour et lghorraireS/lghorraireB pour les horraires
        for(int i = 1; i <= 30;i++)
        {

            if(spe.Contains(i)) //test si la valeurs i est presente dans la liste (veut dire que c'est un jours spéciale)
            {
                dictLG.Add(i,lghorraireS);
            }
            else{
                dictLG.Add(i,lghorraireB);
            }
            
        }

        return dictLG;
        
    }


    static void affiche(Dictionary<int, List<string>> dictLG)
    {
        //permet d'afficher un dictionnaire de type : <int, List<string>>
        foreach(var j in dictLG)
        {
            for(int i = 0;i<j.Value.Count;i++) 
            {
                Console.WriteLine($"la clé : {j.Key},la valeur : {j.Value[i]}");
            }
            
        }
        
    }
}