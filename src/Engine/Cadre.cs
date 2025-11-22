using System;

namespace Engine.Cadre
{
    public struct Cadre
    {
        // Ajout de private, pour éviter qu'on puisse accéder 
        // et modifier ces variables hors de la classe.
        private short x1, y1, x2, y2;

        // Constructeur (publique obligatoire)
        public Cadre(short x1_, short y1_, short x2_, short y2_)
        {
            x1 = x1_;
            y1 = y1_;
            x2 = x2_;
            y2 = y2_;
        }

        // Efface tout l'intérieur du cadre
        public void Clear()
        {
            for (int i = y1+1; i < y2; i++)
            {
                Console.SetCursorPosition(x1+1, i);
                Console.Write(new string(' ', x2 - x1 - 2));
            }
        }

    
        // Fonction Draw
        // Elle permet d'afficher le cadre en lui-même sur l'écran aux coordonnées
        // préalablement entrées en argument du constructeur. (x1, y1, x2, y2)
        public void Draw()
        {
            // Ligne du haut
            Console.SetCursorPosition(x1, y1);
            Console.WriteLine("╭" + new string('─', x2 - x1 - 2) + "╮");

            // Côtés
            for (int i = y1 + 1; i < y2; i++)
            {
                Console.SetCursorPosition(x1, i);
                Console.Write("│");

                Console.SetCursorPosition(x2 - 1, i);
                Console.Write("│");
            }

            // Ligne du bas
            Console.SetCursorPosition(x1, y2);
            Console.WriteLine("╰" + new string('─', x2 - x1 - 2) + "╯");
        }
    }
}
