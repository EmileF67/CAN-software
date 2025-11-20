using System;
using Engine.Cadre;
using Engine.Input;
using Engine.MultipleChoices;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.CursorVisible = false;

        // Création d'un cadre (x=5, y=5, largeur=15, hauteur=5)
        Cadre c = new Cadre(5, 5, 20, 7);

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
            // ugmenter l'entier (en milisecondes) si besoin d'augmenter les performance.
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

        Console.WriteLine();
        Console.WriteLine("Choix sélectionné : " + mc.GetSelectedChoice() + " (index " + mc.GetSelectedIndex() + ")");
    }
}
