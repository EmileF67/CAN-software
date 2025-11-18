using System;
using Engine.Cadre;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Clear();
        Cadre c = new Cadre(5, 5, 15, 20);

        int k = 0;
        while (true) {
            // Afficher le cadre
            c.Draw();

            // Afficher et incrémenter un nombre k
            Console.SetCursorPosition(6, 6);
            Console.Write(k);
            k++;

            Console.SetCursorPosition(0, 0);

            // Stoper pendant 1 seconde
            Thread.Sleep(1000);

        }
    }
}