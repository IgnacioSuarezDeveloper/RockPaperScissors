using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Player
    {
        public int points;

        public RockPaperScisors option;
        public RockPaperScisors ChooseOption()
        {
            string option = "";
             this.option = RockPaperScisors.None;
            while (true)
            {
                Console.WriteLine("turno de jugador para escoger :");
                option = Console.ReadLine();
                if (option == "r" || option == "p" || option == "s")
                {
                    break;
                }
            }
            switch (option)
            {
                case ("r"):
                    this.option = RockPaperScisors.Rock;
                    break;
                case ("p"):
                    this.option = RockPaperScisors.Paper;
                    break;
                case ("s"):
                    this.option = RockPaperScisors.Scisors;
                    break;
            }
            return this.option;
        }
        public void ContinuePlaying(ref bool exit, Narrator narrator)
        {
            while (true)
            {
                narrator.WanaPlayMessage();
                string option = Console.ReadLine();
                if (option != "s")
                {
                    exit = true;
                    break;

                }
                else if (option == "s")
                {
                    break;
                }
            }

        }
    }
}
