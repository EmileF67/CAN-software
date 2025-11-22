using System;
using Engine.Cadre;
using Engine.Input;
using Engine.MultipleChoices;
using Engine.AskNum;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.CursorVisible = false;

        // Création d'un cadre (x=5, y=5, largeur=15, hauteur=5)
        Cadre c = new Cadre(5, 5, 20, 7);
        
        // Cadre de test pour Clear()
        Cadre c2;

        // Création d'un input placé DANS le cadre
        // (juste en dessous de la première ligne utilisable)
        Input input = new Input(6, 6, 13);

        Console.SetCursorPosition(0, 0);
        Console.Write("Nombre de frames calculées puis affichées depuis le lancement du programme :");
        int k = 0;

        while (true)
        {
            // Afficher le cadre
            c.Draw();

            // Afficher et incrémenter un nombre
            Console.SetCursorPosition(0, 1);
            Console.Write(k);
            k++;

            if (k > 750)
            {
                c2 = new Cadre(25, 5, 100, 30);
                c2.Draw();
                c2.Clear();
            }
            else
            {
                Console.SetCursorPosition(30, 20);
                Console.Write($"Ecriture Test {k}");
            }

            // --- Gestion de l'input ---
            input.Draw();  // dessiner la zone d'édition
            
            // Replacer le curseur au bon endroit
            input.PlaceCursor();

            // Lire une touche sans bloquer
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                input.HandleKey(key);

                // Si ENTER → quitter la boucle
                if (input.IsEntered())
                    break;
                    
            }
            // Obligatoir pour un affichage correcte et en limitant le ressources utilisées. A
            // Augmenter l'entier (en milisecondes) si besoin d'augmenter les performance.
            Thread.Sleep(5);
        }

        Console.Clear();
        Console.WriteLine("Vous avez entré : " + input.GetText());

        // --- Test MultipleChoices ---
        string[] options = new string[] { "Rouge", "Vert", "Bleu", "Jaune", "ERTYUIOP", "RFTGYHUJIKOP", "FGHYUJHBNJUHY", "FTGYHUIYGBHJN", "YGHUITYCFGBHKJLIUGYTFY", "HUIYGUJBHKHOIGYUVBHJK", "YUIJIHUGYVHBJNKJOIHUGYBHJ", "HUYGHBJIHUYGTFYBHNJ", "IUHOJUOYTIGUIJOPIUGIY" };
        MultipleChoices mc = new MultipleChoices(6, 3, 3, options);

        while (true)
        {
            mc.Draw();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                mc.HandleKey(key);
                if (mc.IsEntered())
                    break;
            }

            Thread.Sleep(30);
        }

        Console.Clear();
        Console.WriteLine("Choix sélectionné : " + mc.GetSelectedChoice() + " (index " + mc.GetSelectedIndex() + ")");

        // --- Test Saisie de la Date
        input = new Input(6, 6, 2);
        c = new Cadre(4, 5, 28, 7);

        Console.SetCursorPosition(8, 6);
        Console.Write(" / Novembre / 2025");

        c.Draw();

        while(!input.IsEntered())
        {

            input.Draw();
            input.PlaceCursor();
            
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                input.HandleKey(key);
            }

            Thread.Sleep(5);
        }

        Console.Clear();
        Console.WriteLine("Vous avez entré : " + input.GetText());


        // --- Test Saisie de la Date : Suite
        AskNum an = new AskNum(6, 6, 1, 30);
        Console.SetCursorPosition(8, 6);
        Console.Write(" / Novembre / 2025");

        c.Draw();
        
        while(!an.IsEntered())
        {
            an.Draw();
            
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                an.HandleKey(key);
            }

            Thread.Sleep(30);
        }

        Console.WriteLine("\n\n");
        Console.WriteLine("Vous avez entré : " + an.GetText());
    }
}
