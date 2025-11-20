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


    struct reservation
    {
        public string nom;
        public int id; // id de la ligne de bateau utilisée 
        public DateTime date;
        public string heure;
        public DateTime heureValid; // permet la récupération de l'heure actuel avec heureValid = DateTime.Now

        public reservation(string nm ,int ide ,DateTime dt ,string he ,DateTime hV)
        {
            nom = nm;
            id = ide;
            date = dt;
            heure = he;
            heureValid = hV;
            
        }
    }


    static void Main()
    {
        // les jours spéciaux sont les horraires en gris foncer sur le pdf

        //decla
        int choix;
        // ici choix de List au cas ou j'ai besoin de tester si une valeur est présente dedans car plus simple via des List
        List<int> spe = new List<int>{1,2,9,11,16,23,30}; 
        List<string> glHorraireB = new List<string>{"06:50","09:30","12:30","15:00","17:30"}; 
        List<string> glHorraireS = new List<string>{"08:30","11:00","15:45","18:15"};
        List<string> lgHorraireB = new List<string>{"08:05","11:00","13:45","16:15","18:45"};
        List<string> lgHorraireS = new List<string>{"09:45","12:15","17:00","19:30"};
        // Stockage des horraires pout les jours G pour Groix, L pour Lorient, P pour Le Palais et Q pour Quiberon
        Dictionary<int, List<string>> dictLG = new Dictionary<int, List<string>>();
        Dictionary<int, string[]> dictQP = new Dictionary<int, string[]>();
        Dictionary<int, string[]> dictPQ = new Dictionary<int, string[]>();

        //remplissage du dictionnaire dictLG
        dictLG = RempLG(spe,lgHorraireB,lgHorraireS);


        Console.WriteLine("Pour quel jour voulez-vous réserver ? : ");
        choix = int.Parse(Console.ReadLine());
        Console.WriteLine();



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