using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Threading;

using Engine.Cadre;
using Engine.Input;
using Engine.MultipleChoices;
using Engine.AskNum;
// using Extra.SendJson;

// -------------------------------------------------------------------
// TODO
//
// < IMPORTANT >
// Il faut ajouter une option pour automatiquement replir le retour si demandé.
//
// Informations saisies sur le reste de l'écran. (affichange lors de séléction. MultipleChoices -> Popup | Tab -> changer de focus)
//
// Faire en sorte que les inputs soient responsive, donc qu'ils se redimentionnent dynamiquement en fonction de la taille du terminal.
// Faire en sorte qu'une taille minimale soit imposée pour le terminal.
// Faire en sorte qu'on puisse voir les réponses du client lors d'une réservation.
// Ajouter un moyen de revenir sur une réponse (Menu accessible avec une touche en particulier).
//
// -------------------------------------------------------------------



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

        jour = DemanderNombre("Pour quel date voulez-vous réserver ?", "/ Novembre / 2025", 1, 30);
        Console.SetCursorPosition(0, 2);
        Console.Write($"Date de réservation : {jour} / Novembre / 2025");
        
        heure = DemanderHoraireGL(jour, dico) + 1;        // +1 parce qu'on a un décalage de 1 -> les horaires vont de 1 à n
        Console.SetCursorPosition(0, 3);
        Console.Write($"Horraire sélectionnée : {dico[jour+1][heure]}");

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
        Console.Clear();
        Reservation r = new Reservation(nom, trajet, $"2025-11-{date}", info.Second, $"{datetime.Second}{datetime.First}", true);

        tabres.Add(r);
    }

    // Fonction qui renvoie une reservation qui prend en parametre le trajet et qui génére un dictionnaire via le json associé
    static void reserver34(string nom, Dictionary<int, List<List<string>>> dico, int trajet, List<Reservation> tabres)
    {
        //decla
        List<string> info;
        Pair<string, string> datetime;
        string date = "";
        int heure = 0, jour = 0;
        bool verif;

        jour = DemanderNombre("Pour quel date voulez-vous réserver ?", "/ Novembre / 2025", 1, 30);
        Console.SetCursorPosition(0, 2);
        Console.Write($"Date de réservation : {jour} / Novembre / 2025");

        heure = DemanderHorairePQ(jour, dico);
        Console.SetCursorPosition(0, 3);
        Console.Write($"Horraire sélectionnée : {dico[jour][heure][0]}");   // Ca marche, je ne sais pas comment ni pourquoi, mais ça marche. (par tatonement btw)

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

        Console.Clear();
        Reservation r = new Reservation(nom, trajet, $"2025-11-{date}", info[1], $"{datetime.Second}{datetime.First}", verif);

        tabres.Add(r);
        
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
    static List<string> trajet34(Dictionary<int, List<List<string>>> dico, int jour, int heure)
    {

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

    // Extraire les horaires en fonction du jour pour GL
    static List<string> ExtractHorairesGL(int jour, Dictionary<int, List<string>> dictLG)
    {
        List<string> res = new List<string>();
        List<string> temp = dictLG[jour];
        
        for (int j = 0; j < temp.Count; j++)
        {
            res.Add($"{temp[j]}     Oui{new string(' ', 30)}");
        }

        return res;
    }

    // Extraire les horaires en fonction du jour pour PQ
    static List<Pair<string, bool>> ExtractHorairesPQ(int jour, Dictionary<int, List<List<string>>> dictQP)
    {
        List<Pair<string, bool>> res = new List<Pair<string, bool>>();
        List<List<string>> horraires_jour = dictQP[jour];
        Pair<string, bool> temp;

        for (int i = 0; i < horraires_jour.Count; i++)
        {
            // for (int j = 0; i < horraires_jour[i].Count; i++)
            // {
            temp = new Pair<string, bool>
            (
                horraires_jour[i][0].Replace("\"", ""),
                horraires_jour[i][2]=="\"true\""
            );
            res.Add(temp);
            // }
        }

        return res;
    }

    static void AfficherLogo(int x, int y)
    {
        string ligne;
        if (File.Exists("Assets/can-logo"))
        {
            FileStream fs = new FileStream("Assets/can-logo", FileMode.Open, FileAccess.Read);
            StreamReader logo = new StreamReader(fs);

            int i = 0;
            while (!logo.EndOfStream)
            {
                Console.SetCursorPosition(x, 0+i);
                ligne = logo.ReadLine();
                Console.Write($"{ligne}");
                i++;
            }
        }
    }


    // ---------------------------------------------------------------
    // Déclarations de structures
    // ---------------------------------------------------------------    


    struct Pair<T1, T2>
    {
        // Pair permet de faire un couple de valeur comme (a,b) en python mais modifiable
        // Equivalent à std::pair en c++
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
            
            if (age >= 26)
            {
                code = "adu26p";
            } 
            else if (age <= 25 && age >= 18)
            {
                code = "je1825";
            }
            else if (age <= 17 && age >= 4)
            {
                code = "enf417";
            }
            else if (age <= 3 && age >= 0)
            {
                code = "bebe";
            }
            else if (age == -1)
            {
                code = "ancomp";
            }
            else { code = null; }       // Impossible mais on protège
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
            string name = "", pname = "", typeVehi = "";
            bool reponse;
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
            // TODO : délocaliser les demandes d'infos en plusieurs fonctions

            nbPassager = DemanderNombre("Nombre de passagers souhaité ?", "passager(s)", 1, 99);

            // Remplissage du tableau des passagers
            Console.SetCursorPosition(0, 0);
            Console.Write($"Nom{new string(' ', 17)}Prénom{new string(' ', 14)}Age");
            for (int i = 0; i < nbPassager; i++)
            {
                name = InputSimple($"Nom de la personne n°{i+1} ?", 50);
                pname = InputSimple($"Prénom de la personne n°{i+1} ?", 50);
                age = DemanderNombre($"Age de la personne n°{i+1} ?", "ans", 0, 130); // Sah y'a pas à être plus vieux que 130ans, c'est une dingz

                passager = new Passagers(name,pname,age);
                passagers.Add(passager);

                Console.SetCursorPosition(0, 1+i);            // +1 car on affiche les noms des colonnes au dessus
                Console.Write($"{name}{new string(' ', 20-name.Length)}{pname}{new string(' ', 20-pname.Length)}{age}");
            }

            // Animaux de compagnie
            bool animauxdeCompagnie = DemanderOuiNon("Emmener un ou plusieurs animaux de compagnie ?");
            if (animauxdeCompagnie)
            {
                int nbAnimauxDeCompagnie = DemanderNombre("Nombre d'animaux de compagnie souhaités", "animaux de compagnie", 1, 99);
                for (int i = 0; i < nbAnimauxDeCompagnie; i++) {
                    name = InputSimple($"Nom de l'animal de compagnie n°{i+1} ?", 50);
                    pname = InputSimple($"Prénom de l'animal de compagnie n°{i+1} ?", 50);

                    passager = new Passagers(name,pname,-1);
                    passagers.Add(passager);
                }
            }
            
            // Si les véhicules sont autorisés
            if (peut) {
                reponse = DemanderOuiNon("Emmener un ou plusieurs véhicules ?");
                
                if (reponse)
                {
                    qteVehi = DemanderNombre("Nombres de véhicules ?", "véhicule(s)", 1, 20);

                    for (int j = 0; j < qteVehi; j++)
                    {
                        choix = DemanderVehicule();

                        switch(choix)
                        {
                            case 0:  typeVehi = "trot";     break;                                
                            case 1:  typeVehi = "velo";     break;
                            case 2:  typeVehi = "velelec";  break;
                            case 3:  typeVehi = "cartand";  break;
                            case 4:  typeVehi = "mobil";    break;
                            case 5:  typeVehi = "moto";     break;
                            case 6:  typeVehi = "cat1";     break;
                            case 7:  typeVehi = "cat2";     break;
                            case 8:  typeVehi = "cat3";     break;
                            case 9:  typeVehi = "cat4";     break;
                            case 10: typeVehi = "camp";     break;
                        }

                        vehiRes = new Vehicules(typeVehi);

                        vehicules.Add(vehiRes);
                    }
                }
            }       
        }
    }

    // ---------------------------------------------------------------
    // Partie Fonction d'input d'information
    // ---------------------------------------------------------------

    static void Menu()
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        // {DEBUG}
        // Console.Write($"w:{width}, h:{height}");

        int x_logo = width/2 - 41;
        int y_logo = 3;

        AfficherLogo(x_logo, y_logo);

        int x1_cadre = width / 2 - 25 - 10;
        int y1_cadre = height - height / 3 + 5;
        int x2_cadre = width / 2 + 25 + 10;
        int y2_cadre = y1_cadre + 4;
        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);

        Console.SetCursorPosition(x1_cadre+10, y1_cadre + 2);
        Console.Write("Appuyez sur <entrer> pour faire une réservation...");
        cadre.Draw();
        Console.ReadLine();
        Console.Clear();
    }

    static string InputSimple(string text, int size)
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        int x1_cadre = 1;
        int y1_cadre = height - 6;
        int x2_cadre = width - 1;
        int y2_cadre = height - 2;

        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);
        Input input = new Input(x1_cadre+3, y1_cadre+2, size - 4);


        while (!input.IsEntered())
        {
            cadre.Draw();                           // On affiche le cadre

            Console.SetCursorPosition(x1_cadre+3, y1_cadre);
            Console.Write($"[ {text} ]");

            input.Draw();                           // On affiche le texte actuel de l'input
            input.PlaceCursor();                    // On place le curseur à l'endroit où il est sensé se trouver
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);    // On récupère la touche appuyée si il y en a une.
                input.HandleKey(key);               // On la passe à input qui va agir en fonction de la touche.
            }

            Thread.Sleep(5);
        }
        cadre.Clear();
        return input.GetText();
    }

    static int DemanderTrajet()
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        int x1_cadre = 1;
        int y1_cadre = height - 9;
        int x2_cadre = width - 1;
        int y2_cadre = height - 2;

        string[] choices = {
            "Lorient   -> Groix",
            "Groix     -> Lorient",
            "Quiberon  -> Le Palais",
            "Le Palais -> Quiberon"
        };

        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);
        MultipleChoices multiplechoices = new MultipleChoices(x1_cadre+3, y1_cadre+2, 1, choices);


        while (!multiplechoices.IsEntered())
        {
            cadre.Draw();

            Console.SetCursorPosition(x1_cadre+3, y1_cadre);
            Console.WriteLine("[ Pour quel trajet voulez-vous réserver ? ]");
            
            multiplechoices.Draw();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                multiplechoices.HandleKey(key);
            }

            Thread.Sleep(30);
        }
        cadre.Clear();
        return multiplechoices.GetSelectedIndex();
    }

    static int DemanderNombre(string text, string subtext, int min, int max)
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        int x1_cadre = 1;
        int y1_cadre = height - 6;
        int x2_cadre = width - 1;
        int y2_cadre = height - 2;

        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);
        AskNum asknum = new AskNum(x1_cadre+3, y1_cadre+2, min, max);

        Console.SetCursorPosition(x1_cadre+5, y1_cadre+2);
        Console.Write($" {subtext}");

        while (!asknum.IsEntered())
        {
            cadre.Draw();
            asknum.Draw();

            Console.SetCursorPosition(x1_cadre+3, y1_cadre);
            Console.WriteLine($"[ {text} ]");

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                asknum.HandleKey(key);
            }

            Thread.Sleep(30);
        }
        cadre.Clear();
        return asknum.GetText();
    }

    static bool DemanderOuiNon(string text)
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        int x1_cadre = 1;
        int y1_cadre = height - 6;
        int x2_cadre = width - 1;
        int y2_cadre = height - 2;

        string[] choices = {"Oui", "Non"};

        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);
        MultipleChoices multiplechoices = new MultipleChoices(x1_cadre+3, y1_cadre+2, 2, choices);

        while (!multiplechoices.IsEntered())
        {
            cadre.Draw();

            Console.SetCursorPosition(x1_cadre+3, y1_cadre);
            Console.Write($"[ {text} ]");

            multiplechoices.Draw();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                multiplechoices.HandleKey(key);
            }

            Thread.Sleep(30);
        }
        cadre.Clear();
        return (multiplechoices.GetSelectedIndex() == 0);
    }

    static int DemanderVehicule()
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        int x1_cadre = 1;
        int y1_cadre = height - 9;
        int x2_cadre = width - 1;
        int y2_cadre = height - 2;

        string[] choices = {
            "Trotinette électrique",
            "Vélo ou remorque à vélo",
            "Vélo électrique",
            "Vélo cargo ou tandem",
            "Deux roues <= 125cm3",
            "Deux roues > 125cm3",
            "Voiture moins de 4m",
            "Voiture de 4m à 4m39",
            "Voiture de 4m40 à 4m79",
            "Voiture plus de 4m80",
            "Camping car - Véhicule > 2m10 de haut"
        };

        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);
        MultipleChoices multiplechoices = new MultipleChoices(x1_cadre+3, y1_cadre+2, 3, choices);

        while (!multiplechoices.IsEntered())
        {
            cadre.Draw();

            Console.SetCursorPosition(x1_cadre+3, y1_cadre);
            Console.Write($"[ Quel type de véhicule ]");

            multiplechoices.Draw();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                multiplechoices.HandleKey(key);
            }

            Thread.Sleep(30);
        }
        cadre.Clear();
        return multiplechoices.GetSelectedIndex();   
    }

    static int DemanderHoraireGL(int jour, Dictionary<int, List<string>> dico)
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        int x1_cadre = 1;
        int y1_cadre = height - 8;
        int x2_cadre = width - 1;
        int y2_cadre = height - 2;

        List<string> horraires = ExtractHorairesGL(jour, dico);
        string[] choices = new string[horraires.Count];
        for (int i = 0; i < horraires.Count; i++)
        {
            choices[i] = horraires[i];
        }

        y1_cadre -= horraires.Count-1;

        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);
        MultipleChoices multiplechoices = new MultipleChoices(x1_cadre+3, y1_cadre+4, 1, choices);

        Console.SetCursorPosition(x1_cadre+3, y1_cadre+2);
        Console.Write("Horraire  Possibilité d'emmener un véhicule");
        
        while (!multiplechoices.IsEntered())
        {
            cadre.Draw();

            Console.SetCursorPosition(x1_cadre+3, y1_cadre);
            Console.Write("[ Pour quel heure voulez-vous réserver ? ]");

            multiplechoices.Draw();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                multiplechoices.HandleKey(key);
            }

            Thread.Sleep(30);
        }
        cadre.Clear();
        return multiplechoices.GetSelectedIndex();
    }

    static int DemanderHorairePQ(int jour, Dictionary<int, List<List<string>>> dico)
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        int x1_cadre = 1;
        int y1_cadre = height - 8;
        int x2_cadre = width - 1;
        int y2_cadre = height - 2;

        List<Pair<string, bool>> horraires = ExtractHorairesPQ(jour, dico);
        string[] choices = new string[horraires.Count];
        string temp_text;
        for (int i = 0; i < horraires.Count; i++)
        {
            if (horraires[i].Second) { temp_text = "Oui"; } 
            else { temp_text = "Non"; }
            choices[i] = $"{horraires[i].First}     {temp_text}{new string(' ', 30)}";
        }

        y1_cadre -= horraires.Count-1;

        Cadre cadre = new Cadre(x1_cadre, y1_cadre, x2_cadre, y2_cadre);
        MultipleChoices multiplechoices = new MultipleChoices(x1_cadre+3, y1_cadre+4, 1, choices);

        Console.SetCursorPosition(x1_cadre+3, y1_cadre+2);
        Console.Write("Horraire  Possibilité d'emmener un véhicule");
        
        while (!multiplechoices.IsEntered())
        {
            cadre.Draw();

            Console.SetCursorPosition(x1_cadre+3, y1_cadre);
            Console.Write("[ Pour quel heure voulez-vous réserver ? ]");

            multiplechoices.Draw();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                multiplechoices.HandleKey(key);
            }

            Thread.Sleep(30);
        }
        cadre.Clear();
        return multiplechoices.GetSelectedIndex();
    }

    // ---------------------------------------------------------------
    // Partie principale du programme
    // ---------------------------------------------------------------

    // Affiche un petit menu pendant <i> secondes pour proposer une expérience optimale.
    static void MessageDebut()
    {
        Console.Clear();

        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        string message = "Pour une meilleur expérience, veuillez mettre le terminal en plein écran.";

        int x1 = width/2 - message.Length/2 - 2;
        int y1 = height/2 - 3;
        int x2 = width/2 + message.Length/2 + 3;
        int y2 = height/2 + 3;

        Cadre cadre = new Cadre(x1, y1, x2, y2);
        cadre.Draw();

        Console.SetCursorPosition(x1 + 2, y1 + 3);
        Console.Write(message);

        int i = 9;
        while (i > 0)
        {
            Console.SetCursorPosition(width/2 - 12, height/2 - 2);
            Console.Write($"{new string(' ', 10 - i)}{new string('=', i)} {i} {new string('=', i)}{new string(' ', 10)}");
            Console.SetCursorPosition(width/2 - 12, height/2 + 2);
            Console.Write($"{new string(' ', 10 - i)}{new string('=', i)} {i} {new string('=', i)}{new string(' ', 10)}");
            i -= 1;
            Thread.Sleep(1000);
        }

        Console.Clear();
    }

    static void InitialisationConsole()
    {
        Console.Clear();
        Console.CursorVisible = false;
        // VerifBonneTaille();
        MessageDebut();
    }

    static void Principale()
    {
        // Note : Les jours spéciaux sont les horraires en gris foncer sur le pdf

        // Déclaration
        int nbRes = 0;
        int trajet;     // Liaison de la reservation
        string nom;
        bool rep = true;
        List<Reservation> tabres = new List<Reservation>();
        Dictionary<int, List<string>> dictLG = new Dictionary<int, List<string>>();
        Dictionary<int, List<string>> dictGL = new Dictionary<int, List<string>>();
        Dictionary<int, List<List<string>>> dictQP = new Dictionary<int, List<List<string>>>();
        Dictionary<int, List<List<string>>> dictPQ = new Dictionary<int, List<List<string>>>();

        // ---------------------------------------------------------------------------------------
        // TODO {Emile} remplire ces bases si elles sont demandées uniquement ???
        // ---------------------------------------------------------------------------------------
        dictLG = RempBase(1);   // remplissage du dictionnaire des horraires Lorient --> Groix
        dictGL = RempBase(2);   // remplissage du dictionnaire des horraires Groix --> Lorient
        dictQP = RempSpe(3);    // remplissage du dictionnaire des horraires Quiberon --> LePalais
        dictPQ = RempSpe(4);    // remplissage du dictionnaire des horraires LePalais --> Quiberon

        Menu();

        nom = InputSimple("Pour quel nom réservez-vous ?", 50);
        Console.SetCursorPosition(0, 0);
        Console.Write($"Réservation au nom de : {nom}");

        while (rep)
        {
            trajet = DemanderTrajet();
            Console.SetCursorPosition(0, 1);
            // Selection du trajet
            switch (trajet+1)
            {
                case 1:
                    Console.Write($"Trajet choisi : Lorient -> Groix");
                    reserver12(nom,dictLG,trajet,tabres);
                    break;

                case 2:
                    Console.Write($"Trajet choisi : Groix -> Lorient");
                    reserver12(nom,dictGL,trajet,tabres);
                    break;

                case 3:
                    Console.Write($"Trajet choisi : Quiberon -> Le Palais");
                    reserver34(nom,dictQP,trajet,tabres);
                    break;

                case 4:
                    Console.Write($"Trajet choisi : Le Palais -> Quiberon");
                    reserver34(nom,dictPQ,trajet,tabres);
                    break;
            }

            nbRes++;
            
            Console.Clear();
            rep = DemanderOuiNon("Voulez-vous faire une autre réservation");
        }
        genererJSONres(tabres);
    }


    static void Main()
    {
        InitialisationConsole();
        Principale();
        Console.Clear();
        Console.WriteLine("\nMerci de votre confiance. Nous espérons vous revoir bientôt.\n");
    }
}