using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

using Engine.Cadre;
using Engine.Input;
using Engine.MultipleChoices;
using Engine.AskNum;
// using Extra.SendJson;

class Program
{
    // ---------------------------------------------------------------
    // Déclarations de fonctions utilitaires
    // ---------------------------------------------------------------

    // Permet de créer et de remplir un dictionnaire via un csv
    // Parcourt chaque ligne du csv et ajoute les informations extraites dans le dictionnaire
    static Dictionary<int, List<string>> RempBase(int trajet)
    {

        // Déclaration
        string ligne;
        char[] separateur = new char[] {';'};
        string[] temp;
        int i = 1;
        Dictionary<int, List<string>> dico = new Dictionary<int, List<string>>();

        if(File.Exists($"trajet{trajet}.csv"))
        {
            FileStream fs = new FileStream($"trajet{trajet}.csv",FileMode.Open, FileAccess.Read);
            StreamReader reserv = new StreamReader(fs);
            while(!reserv.EndOfStream)
            {
                ligne = reserv.ReadLine();
                temp = ligne.Split(separateur);
                if (!dico.ContainsKey(i))
                {
                    dico[i] = new List<string>(); // Si dico[i] n'éxiste pas alors on crée la liste
                }
                for(int j = 1; j < temp.Length; j++)
                {
                    dico[i].Add(temp[j]); // Ajout des horraires
                }
                i++;
            }
        }

        return dico;
        
    }

    // Permet de créer et de remplir un dictionnaire via un csv
    // Parcourt chaque ligne du csv et ajoute les informations extraites dans le dictionnaire
    static Dictionary<int, List<List<string>>> RempSpe(int trajet)
    {

        // Déclaration
        string ligne;
        char[] separateur = new char[] {';'};
        string[] temp;
        int i = 1, j = 1;
        Dictionary<int, List<List<string>>> dico = new Dictionary<int, List<List<string>>>();

        if(File.Exists($"trajet{trajet}.csv"))
        {
            FileStream fs = new FileStream($"trajet{trajet}.csv",FileMode.Open, FileAccess.Read);
            StreamReader reserv = new StreamReader(fs);
            while(!reserv.EndOfStream)
            {
                ligne = reserv.ReadLine();
                temp = ligne.Split(separateur);
                
                if (!dico.ContainsKey(i))
                {
                    dico[i] = new List<List<string>>(); // Si dico[i] n'éxiste pas alors on créer la liste
                }

                
                while(j+2 <= temp.Length)
                {
                    List<string> tempL = new List<string>(); // Liste temporaire pour y mettre les infos en dessous
                    tempL.Add(temp[j]); // l'horraire
                    tempL.Add(temp[j+1]); // type de bateau
                    tempL.Add(temp[j+2]); // peut-on mettre des vehicules
                    dico[i].Add(tempL); // ajout de la liste au dico
                    j+=3;
                }
                j = 1;
                i++;
            }
        }

        return dico;
        
    }

    // Fonction qui renvoie une reservation qui prend en parametre le trajet et qui génére un dictionnaire via le json associé.
    static void reserver12(string nom,Dictionary<int, List<string>> dico, int trajet, List<Reservation> tabres)
    {
        // Déclaration
        Pair<int, string> info;
        Pair<string, string> datetime;
        string date = "";
        int heure = 0, jour = 0;

        Console.WriteLine("Pour quel jour voulez-vous réserver ? :");
        jour = int.Parse(Console.ReadLine());
        menuJour12(jour,dico);
        Console.WriteLine("Pour quel heure voulez-vous réserver ? : ");
        heure = int.Parse(Console.ReadLine());
        info = trajet12(dico,jour,heure);

        datetime = getDate();

        if (info.First < 10)
        {
            date = $"0{info.First}";
        }
        else
        {
            date = $"{info.First}";
        }

        Reservation r = new Reservation(nom, trajet, $"2025-11-{date}", info.Second, $"{datetime.Second}{datetime.First}", true);

        tabres.Add(r);
    }

    // Fonction qui renvoie une reservation qui prend en parametre le trajet et qui génére un dictionnaire via le json associé
    static void reserver34(string nom,Dictionary<int, List<List<string>>> dico, int trajet, List<Reservation> tabres)
    {
        //decla
        List<string> info;
        Pair<string, string> datetime;
        string date = "";
        int heure = 0, jour = 0;
        bool verif;

        Console.WriteLine("Pour quel jour voulez-vous réserver ? :");
        jour = int.Parse(Console.ReadLine());
        menuJour34(jour,dico);
        Console.WriteLine("Pour quel heure voulez-vous réserver ? : ");
        heure = int.Parse(Console.ReadLine());
        info = trajet34(dico,jour,heure);

        datetime = getDate();

        if (int.Parse(info[0]) < 10)
        {
            date = $"0{info[0]}";
        }
        else
        {
            date = $"{info[0]}";
        }

        if (info[2] == "\"true\"")
        {
            verif = true;
        }
        else
        {
            verif = false;
        }

        Reservation r = new Reservation(nom, trajet, $"2025-11-{date}", info[1], $"{datetime.Second}{datetime.First}", verif);

        tabres.Add(r);
        
    }

    // Affiche les heures disponible pour le jour voulu pour les trajet 1,2
    static void menuJour12(int jour, Dictionary<int, List<string>> dictLG)
    {

        Console.WriteLine("Voici les horraires de bateau disponible pour ce jour : \n");
        foreach (var item in dictLG.Keys)
        {
            if (jour == item)
            {
                for (int j = 0; j < dictLG[item].Count; j++)
                {
                    Console.Write($"Horraire {j + 1} --> {dictLG[item][j]} \n");
                }
                Console.WriteLine();
            }
        }
    }


    // Affiche les heures disponible pour le jour voulu pour les trajet 3,4
    static void menuJour34(int jour, Dictionary<int, List<List<string>>> dico)
    {

        Console.WriteLine("Voici les horraires de bateau disponible pour ce jour : \n");
        foreach (var item in dico.Keys)
        {
            if (jour == item)
            {
                for (int i = 0; i < dico[item].Count; i++)
                {
                    Console.Write($"Horraire {i+1} --> {dico[item][i][0]} \n");
                    Console.Write($"Possibilité d'apporter un véhicule pour cette heure : ");
                    if (dico[item][i][2] == dico[item][0][2])
                    {
                        Console.Write("Oui \n");
                    }
                    else
                    {
                        Console.Write("Non \n");
                    }
                }
                Console.WriteLine();
            }
        }
    }

    // Selectionne l'heure voulu dans un dictionnaire pour les trajet 1,2
    static Pair<int, string> trajet12(Dictionary<int, List<string>> dico, int jour, int heure)
    {

        // Decla
        Pair<int, string> info;
        string heureRes = "";
        

        foreach (var item in dico.Keys)
        {
            if (jour == item)
            {
                heureRes = dico[item][heure-1];
            }
        }
        
        info = new Pair<int, string>(jour, heureRes);
        
        return info;
    }

    // Selectionne l'heure voulu dans un dictionnaire pour les trajet 3,4
    static List<string> trajet34(Dictionary<int, List<List<string>>> dico, int jour, int heure){

        // Decla
        List<string> info = new List<string>();
        string heureRes = "";
        string peut = "";
        

        foreach (var item in dico.Keys)
        {
            if (jour == item)
            {
                heureRes = dico[item][heure-1][0];
                peut = dico[item][heure-1][2];
            }
        }
        
        info.Add($"{jour}"); info.Add(heureRes); info.Add(peut);
        
        return info;
    }

    // Permet d'obtenir la date de la réservation
    static Pair<string, string> getDate()
    {
        string hour = "";
        string date = "";
        
        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        DateTime dateT = DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime;
        string[] both = dateT.ToString().Split(' ');

        date = both[0];
        hour = both[1];

        Pair<string, string> datetime = new Pair<string, string>(date, hour);
        return datetime;
    }

    // Génère le JSON de la réservation 
    // Sacré merdier cette fonction MDRRRRR 
    // Honnêtement, faut pas essayer de comprendre. Il faut juste savoir que ça écrit dans le json à la main.
    static void genererJSONres(List<Reservation> tabres)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("[");

        for (int i = 0; i < tabres.Count; i++)
        {
            var r = tabres[i];
            if (i > 0) sb.Append(",\n");

            sb.Append("\n  {");
            sb.Append("\n    \"reservation\": {");
            sb.AppendFormat("\n      \"nom\": \"{0}\",", EscapeJson(r.nom));
            sb.AppendFormat("\n      \"idLiaison\": {0},", r.id);
            sb.AppendFormat("\n      \"date\": \"{0}\",", EscapeJson(r.date));
            sb.AppendFormat("\n      \"heure\": \"{0}\",", EscapeJson(r.heure));
            sb.AppendFormat("\n      \"horodatage\": \"{0}\"", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.Append("\n    },");

            // Pour chaque passagers
            sb.Append("\n    \"passagers\": [");
            for (int p = 0; p < r.passagers.Count; p++)
            {
                var pg = r.passagers[p];
                if (p > 0) sb.Append(",");
                sb.AppendFormat("\n      {{\"nom\": \"{0}\", \"prenom\": \"{1}\", \"codeCategorie\": \"{2}\"}}", EscapeJson(pg.nom), EscapeJson(pg.prenom), EscapeJson(pg.code));
            }
            sb.Append("\n    ],");

            sb.Append("\n    \"vehicules\": [");
            // compter les véhicules par type
            Dictionary<string,int> counts = new Dictionary<string,int>();
            foreach (var v in r.vehicules)
            {
                if (counts.ContainsKey(v.type)) counts[v.type]++;
                else counts[v.type] = 1;
            }
            int vi = 0;
            foreach (var kv in counts)
            {
                if (vi > 0) sb.Append(",");
                sb.AppendFormat("\n      {{\"codeCategorie\": \"{0}\", \"quatite\": {1}}}", EscapeJson(kv.Key), kv.Value);
                vi++;
            }
            sb.Append("\n    ]");

            sb.Append("\n  }");
        }

        sb.Append("\n]");

        File.WriteAllText("Reservation.json", sb.ToString());

        Console.WriteLine("Merci de votre confiance, votre commande à été prise en compte !");
    }

    // Fonction utilitaire réservée à genererJSONres()
    static string EscapeJson(string s)
    {
        if (s == null) return "";
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
    }

    // ---------------------------------------------------------------
    // Déclarations de structures
    // ---------------------------------------------------------------    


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

    struct Passagers
    {
        public string nom;
        public string prenom;
        public string code;

        public Passagers(string nm, string pn, int age)
        {
            nom = nm;
            prenom = pn;
            
            if (age >= 25)
            {
                code = "adu26p";
            } 
            else if (age < 25 && age > 17)
            {
                code = "je1825";
            }
            else if (age < 18 && age > 3)
            {
                code = "enf417";
            }
            else if (age <= 3)
            {
                code = "bebe";
            }
            else
            {
                code = "tvieux";
            }
        }
    }

    struct Vehicules
    {

        public string type;

        public Vehicules(string tp)
        {
            type = tp;
        }
    }

    struct Reservation
    {
        public string nom;
        public int id;                  // Id de la ligne de bateau utilisée 
        public string date;             // Jour choisi
        public string heure;            // Heure choisie
        public string heureValid;       // Permet la récupération de l'heure actuelle avec heureValid = DateTime.Now
        public List<Passagers> passagers;
        public List<Vehicules> vehicules;

        // Constructeur
        // ---------------------------------------------------------------
        // Délocaliser les demandes d'infos pour remplir cette structure
        // ---------------------------------------------------------------
        public Reservation(string nm ,int ide ,string dt ,string he ,string hV, bool peut)
        {
            // Note : peut = véhicules autorisés

            // Déclaration
            string name = "", pname = "", typeVehi = "", reponse = "";
            int age = 0, choix = 0, qteVehi = 0, nbPassager = 0;
            Passagers passager;
            Vehicules vehiRes;

            nom = nm;
            id = ide;
            date = dt;
            heure = he;
            heureValid = hV;
            passagers = new List<Passagers>();
            vehicules = new List<Vehicules>();

            // ---- Début de la récolte d'information ----
            Console.WriteLine("Combien il y a de passager ? : ");
            nbPassager = int.Parse(Console.ReadLine());

            // Remplissage du tableau des passagers
            for (int i = 0; i < nbPassager; i++)
            {
                Console.WriteLine("Veuillez insérer le nom de la personne : ");
                name = Console.ReadLine();

                Console.WriteLine("Veuillez insérer le prénom de la personne : ");
                pname = Console.ReadLine();

                Console.WriteLine("Veuillez insérer l'age de la personne : ");
                age = int.Parse(Console.ReadLine());

                passager = new Passagers(name,pname,age);
                passagers.Add(passager);
            }
            
            // Si les véhicules sont autorisés
            if (peut) {
                // ---------------------------------------------------------------
                // Ajouter un ToLower pour gérer plus de cas
                // ---------------------------------------------------------------
                while (reponse != "Oui" && reponse != "Non")
                {
                    Console.WriteLine("Voule-vous emmenez avec vous un ou des véhicules (Oui ou Non)");
                    reponse = Console.ReadLine();

                    if (reponse != "Oui" && reponse != "Non")
                    {
                        Console.WriteLine("réponse non valide veuillez recommencer");
                    }
                }
                
                if (reponse == "Oui")
                {
                    Console.WriteLine("Veuillez insérez le nombre de véhicules que vous aller emmener avec vous --> ");
                    qteVehi = int.Parse(Console.ReadLine());
                    for (int j = 0;j<qteVehi;j++)
                    {
                        Console.WriteLine("Veuillez sélectionner le type de véhicules :\n1) trotinettes \n2) vélo\n3) voiture citadine\n4) voiture familiale\n5) quatre quatre\n\nVotre choix --> ");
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

                        vehiRes = new Vehicules(typeVehi);

                        vehicules.Add(vehiRes);
                    }
                }
            }       
        }
    }

    // ---------------------------------------------------------------
    // Partie principale du programme
    // ---------------------------------------------------------------

    static void InitialisationConsole()
    {
        Console.Clear();
        Console.CursorVisible = false;
    }

    static void Principale()
    {
        // Note : Les jours spéciaux sont les horraires en gris foncer sur le pdf

        // Déclaration
        int nbRes = 0;
        bool estFaux = true;
        string trajet; // Liaison de la reservation
        string nom, rep = "";
        List<Reservation> tabres = new List<Reservation>();
        Dictionary<int, List<string>> dictLG = new Dictionary<int, List<string>>();
        Dictionary<int, List<string>> dictGL = new Dictionary<int, List<string>>();
        Dictionary<int, List<List<string>>> dictQP = new Dictionary<int, List<List<string>>>();
        Dictionary<int, List<List<string>>> dictPQ = new Dictionary<int, List<List<string>>>();

        // ---------------------------------------------------------------------------------------
        // {Emile} remplire ces bases si elles sont demandées uniquement ???
        // ---------------------------------------------------------------------------------------
        // remplissage du dictionnaire des horraires Lorient --> Groix
        dictLG = RempBase(1);
        // remplissage du dictionnaire des horraires Groix --> Lorient
        dictGL = RempBase(2);
        // remplissage du dictionnaire des horraires Quiberon --> LePalais
        dictQP = RempSpe(3);
        // remplissage du dictionnaire des horraires LePalais --> Quiberon
        dictPQ = RempSpe(4);

        
        // { DEBUG }
        // Affichage des tableaux
        // affiche1(dictGL);
        // affiche1(dictLG);
        // affiche2(dictQP);
        // affiche2(dictPQ);

        Console.WriteLine("Pour quel nom réservez-vous ? : ");
        nom = Console.ReadLine();

        // ---------------------------------------------------------------------------------------
        // TODO : générer les jsons
        // ---------------------------------------------------------------------------------------
        // genererJson(dictGL, 1);
        // genererJson(dictLG, 2);

        while (rep != "Non")
        {
            rep = "";
            trajet = "";
            estFaux = true;
            // Demande pour le trajet
            Console.WriteLine("Pour quel trajet voulez-vous réserver ? ");
            Console.WriteLine("1 - Lorient -> Groix");
            Console.WriteLine("2 - Groix -> Lorient");
            Console.WriteLine("3 - Quiberon -> Le Palais");
            Console.WriteLine("4 - Le Palais -> Quiberon");

            // Test si la reponse est valide
            while(estFaux)
            {
                Console.Write("\nVotre réponse --> ");
                trajet = Console.ReadLine();
                if(trajet == "1" || trajet == "2" || trajet == "3" || trajet == "4")
                {
                    estFaux = false;
                }else{
                    Console.WriteLine("\nLa réponse que vous avez entrez n'est pas valide veuillez recommencer !");
                }
            }

            // Selection du trajet
            switch (trajet)
            {
                case "1":
                    reserver12(nom,dictLG,int.Parse(trajet),tabres);
                    break;

                case "2":
                    reserver12(nom,dictGL,int.Parse(trajet),tabres);
                    break;

                case "3":
                    reserver34(nom,dictQP,int.Parse(trajet),tabres);
                    break;

                case "4":
                    reserver34(nom,dictPQ,int.Parse(trajet),tabres);
                    break;
            }

            nbRes++; // Le nombre de réservation faite
            
            Console.Clear();
            
            while (rep != "Oui" && rep != "Non")
            {
                Console.WriteLine("Voulez-vous faire une autre reservation ? : ");
                rep = Console.ReadLine();

                if (rep != "Oui" && rep != "Non")
                {
                    Console.WriteLine("valeur non conforme : recomencer");
                }
                else
                {
                    break;
                }
            }


        }
        genererJSONres(tabres);
    }

    static void Main()
    {
        // InitialisationConsole();
        Principale();
    }
}