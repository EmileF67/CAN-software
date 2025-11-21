using System;
using System.Collections.Generic;

namespace Engine.AskNum
{
    public struct AskNum
    {
        private int x;
        private int y;
        private int min;
        private int max;
        
        private int num;
        private bool entered;

        // Constructeur
        public AskNum(int x_, int y_, int min_, int max_)
        {
            x = x_;
            y = y_;

            min = min_;
            max = max_;

            num = min;
            entered = false;
        }


        public bool IsEntered() => entered;
        public int GetText() => num;


        public void Draw()
        {
            string text;
            if (num <= 9)
            {
                text = $"0{num}";
            }
            else
            {
                text = $"{num}";
            }
            Console.SetCursorPosition(x, y);
            Console.Write(text);
        }


        public void HandleKey(ConsoleKeyInfo keyInfo)
        {
            // --- Down arrow ---
            if (keyInfo.Key == ConsoleKey.DownArrow && num > min)
            {
                num--;
            }

            // --- Up arrow ---
            else if (keyInfo.Key == ConsoleKey.UpArrow && num < max)
            {
                num++;
            }

            // --- Enter ---
            else if (keyInfo.Key == ConsoleKey.Enter)
            {
                entered = true;
            }
        }
    }
}