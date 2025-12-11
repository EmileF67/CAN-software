using System;
using System.IO;
using System.Text;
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
        public string date;  // jour choisi
        public string heure; //heure choisie
        public string heureValid; // permet la récupération de l'heure actuel avec heureValid = DateTime.Now
        public List<Passagers> pass;
        public List<Vehicules> vehi;

        public Reservation(string nm ,int ide ,string dt ,string he ,string hV, bool peut)
        {

            //decla
            string name = "", pname = "", typeVehi = "", reponse = "";
            int age = 0, choix = 0, qteVehi = 0, nbPassager = 0;
            Passagers passager;
            Vehicules vehiRes;

            nom = nm;
            id = ide;
            date = dt;
            heure = he;
            heureValid = hV;
            pass = new List<Passagers>();
            vehi = new List<Vehicules>();

            Console.WriteLine("Combien il y a de passager ? : ");
            nbPassager = int.Parse(Console.ReadLine());

            //remplissage tu tableau des passagers
            for(int i = 0;i<nbPassager;i++){
                Console.WriteLine("Veuillez insérer le nom de la personne : ");
                name = Console.ReadLine();
                Console.WriteLine("Veuillez insérer le prénom de la personne : ");
                pname = Console.ReadLine();
                Console.WriteLine("Veuillez insérer l'age de la personne : ");
                age = int.Parse(Console.ReadLine());
                passager = new Passagers(name,pname,age);
                pass.Add(passager);
            }
            
            if(peut){

                while(reponse != "Oui" && reponse != "Non"){
                    Console.WriteLine("Voule-vous emmenez avec vous un ou des véhicules (Oui ou Non)");
                    reponse = Console.ReadLine();

                    if(reponse != "Oui" && reponse != "Non"){
                        Console.WriteLine("réponse non valide veuillez recommencer");
                    }
                }
                
                if(reponse == "Oui"){
                    Console.WriteLine("Veuillez insérez le nombre de véhicules que vous aller emmener avec vous --> ");
                    qteVehi = int.Parse(Console.ReadLine());
                    for(int j = 0;j<qteVehi;j++){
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

                        vehiRes = new Vehicules(typeVehi);

                        vehi.Add(vehiRes);
                    }
                }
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
                } 
                else if (age < 25 && age > 17)
                {
                    code = "je1825";
                }
                else if(age < 18 && age > 3)
                {
                    code = "enf417";
                }
                else if(age <= 3)
                {
                    code = "bebe";
                }
                else
                {
                    code = "tvieux";
                }
            }
        }


        public struct Vehicules
        {

            public string type;

            public Vehicules(string tp)
            {
                type = tp;
            }
        }
    }


    static void Main()
    {
        // Les jours spéciaux sont les horraires en gris foncer sur le pdf

        // Déclaration
        int nbRes = 0;
        bool estFaux = true;
        string trajet = ""; //liaison de la reservation
        string nom = "", rep = "";
        List<Reservation> tabres = new List<Reservation>();

        // Ici choix de List au cas ou j'ai besoin de tester si une valeur est présente dedans car plus simple via des List
        // List<int> spe = new List<int>{1,2,9,11,16,23,30}; 
        // List<string> glHorraireB = new List<string>{"06:50","09:30","12:30","15:00","17:30"}; 
        // List<string> glHorraireS = new List<string>{"08:30","11:00","15:45","18:15"};
        // List<string> lgHorraireB = new List<string>{"08:05","11:00","13:45","16:15","18:45"};
        // List<string> lgHorraireS = new List<string>{"09:45","12:15","17:00","19:30"};
        // Stockage des horraires pout les jours G pour Groix, L pour Lorient, P pour Le Palais et Q pour Quiberon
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



        // Affichage des tableaux
        affiche1(dictGL);
        affiche1(dictLG);
        affiche2(dictQP);
        affiche2(dictPQ);
        Console.WriteLine("Pour quel nom réservez-vous ? : ");
        nom = Console.ReadLine();

        // ---------------------------------------------------------------------------------------
        // TODO : générer les jsons
        // ---------------------------------------------------------------------------------------
        // genererJson(dictGL, 1);
        // genererJson(dictLG, 2);

        while(rep != "Non"){
            rep = "";
            trajet = "";
            estFaux = true;
            // Demande pour le trajet
            Console.WriteLine("Pour quel trajet voulez-vous réserver ? ");
            Console.WriteLine("1 pour Lorient – Groix (id 1) ");
            Console.WriteLine("2 pour Groix – Lorient (id 2) ");
            Console.WriteLine("3 pour Quiberon – Le Palais (id 3) ");
            Console.WriteLine("4 pour Le Palais – Quiberon (id 4) ");

            // Test si la reponse est valide
            while(estFaux)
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
            }

            // Selection du trajet
            switch(trajet)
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
            
            while(rep != "Oui" && rep != "Non"){
                Console.WriteLine("Voulez-vous faire une autre reservation ? : ");
                rep = Console.ReadLine();

                if(rep != "Oui" && rep != "Non"){
                    Console.WriteLine("valeur non conforme recomencer");
                }
            }


        }

        genererJSONres(tabres);

    }

    // Génère le JSON de la réservation 
    static void genererJSONres(List<Reservation> tabres){

        // Déclaration
        FileStream fs = new FileStream("Reservation.json",FileMode.Create, FileAccess.Write);
        StreamWriter reserv = new StreamWriter(fs);

        foreach(var item in tabres){
            reserv.WriteLine(item);
        }

        Console.WriteLine("Merci de votre confiance, votre commande à été prise en compte !");
    }


    // static void afficherRes(Reservation res){

    //     //decla
    //     int i = 1, j = 1;

    //     Console.WriteLine($"{res.nom} {res.id} {res.date} {res.heure} {res.heureValid}");

    //     foreach(var item2 in res.pass){
    //         Console.WriteLine($"le passager n°{j} est : {item2.nom} {item2.prenom}");
    //         j++;
    //     }

    //     foreach(var item in res.vehi){
    //         Console.WriteLine($"le véhicule n°{i} est : {item.type}");
    //         i++;
    //     }
    // }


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

        if(info.First < 10){
            date = $"0{info.First}";
        }else{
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

        if(int.Parse(info[0]) < 10){
            date = $"0{info[0]}";
        }else{
            date = $"{info[0]}";
        }

        if(info[2] == "\"true\""){
            verif = true;
        }else{
            verif = false;
        }

        Reservation r = new Reservation(nom, trajet, $"2025-11-{date}", info[1], $"{datetime.Second}{datetime.First}", verif);

        tabres.Add(r);
        
    }

    // static void genererJson(Dictionary<int, List<string>> dico, int nbRes){

    //     //decla
    //     string ligne;

    //     FileStream fs = new FileStream($"trajet{nbRes}.csv",FileMode.Create, FileAccess.Write);
    //     StreamWriter reserv = new StreamWriter(fs);

    //     foreach(var cle in dico.Keys){
    //         ligne = $"{cle}";
    //         for(int i = 0; i < dico[cle].Count; i++){
    //             ligne += $";{dico[cle][i]}";
    //         }
    //         reserv.WriteLine(ligne);
            
    //     }

    //     reserv.Close();
    // }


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

        if(File.Exists($"trajet{trajet}.csv")){
            FileStream fs = new FileStream($"trajet{trajet}.csv",FileMode.Open, FileAccess.Read);
            StreamReader reserv = new StreamReader(fs);
            while(!reserv.EndOfStream)
            {
                ligne = reserv.ReadLine();
                temp = ligne.Split(separateur);
                if (!dico.ContainsKey(i)){
                    dico[i] = new List<string>(); // Si dico[i] n'éxiste pas alors on crée la liste
                }
                for(int j = 1; j < temp.Length; j++){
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

        if(File.Exists($"trajet{trajet}.csv")){
            FileStream fs = new FileStream($"trajet{trajet}.csv",FileMode.Open, FileAccess.Read);
            StreamReader reserv = new StreamReader(fs);
            while(!reserv.EndOfStream)
            {
                ligne = reserv.ReadLine();
                temp = ligne.Split(separateur);
                
                if (!dico.ContainsKey(i)){
                    dico[i] = new List<List<string>>(); // Si dico[i] n'éxiste pas alors on créer la liste
                }

                
                while(j+2 <= temp.Length){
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
    


    // Affiche les dicionnaires choisis (valeur = liste)
    static void affiche1(Dictionary<int, List<string>> dico)
    {
        // Permet d'afficher un dictionnaire de type : <int, List<string>>
        foreach(var j in dico)
        {
            for(int i = 0;i<j.Value.Count;i++) 
            {
                Console.WriteLine($"la clé : {j.Key},la valeur : {j.Value[i]}");
            }
            
        }
        
    }

    // Affiche les dicionnaires choisis (valeur = liste de liste)
    static void affiche2(Dictionary<int, List<List<string>>> dico)
    {
        // Permet d'afficher un dictionnaire de type : <int, List<string>>
        foreach(var j in dico)
        {
            for(int i = 0;i<j.Value.Count;i++) 
            {
                for(int h = 0; h < j.Value[i].Count; h++){  // j.Value[i].Count == la longeur de la ieme liste dans la liste
                    Console.WriteLine($"la clé : {j.Key},la valeur : {j.Value[i][h]}");
                }
                
            }
            
        }
        
    }



    // Selectionne l'heure voulu dans un dictionnaire pour les trajet 1,2
    static Pair<int, string> trajet12(Dictionary<int, List<string>> dico, int jour, int heure){

        // Decla
        Pair<int, string> info;
        string heureRes = "";
        

        foreach(var item in dico.Keys){
            if(jour == item){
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
        

        foreach(var item in dico.Keys){
            if(jour == item){
                heureRes = dico[item][heure-1][0];
                peut = dico[item][heure-1][2];
            }
        }
        
        info.Add($"{jour}"); info.Add(heureRes); info.Add(peut);
        
        return info;
    }

    // Affiche les heures disponible pour le jour voulu pour les trajet 1,2
    static void menuJour12(int jour, Dictionary<int, List<string>> dictLG){

        Console.WriteLine("Voici les horraires de bateau disponible pour ce jour : \n");
        foreach(var item in dictLG.Keys){
            if(jour == item){
                for(int j = 0; j < dictLG[item].Count; j++){
                    Console.Write($"Horraire {j + 1} --> {dictLG[item][j]} \n");
                }
                Console.WriteLine();
                
            }

        }

    }


    // Affiche les heures disponible pour le jour voulu pour les trajet 3,4
    static void menuJour34(int jour, Dictionary<int, List<List<string>>> dico){

        Console.WriteLine("Voici les horraires de bateau disponible pour ce jour : \n");
        foreach(var item in dico.Keys){
            if(jour == item){
                for(int i = 0; i < dico[item].Count; i++){
                    Console.Write($"Horraire {i+1} --> {dico[item][i][0]} \n");
                    Console.Write($"Possibilité d'apporter un véhicule pour cette heure : ");
                    if(dico[item][i][2] == dico[item][0][2]){
                        Console.Write("Oui \n");
                    }else{
                        Console.Write("Non \n");
                    }
                }
                Console.WriteLine();
            }

        }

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
}