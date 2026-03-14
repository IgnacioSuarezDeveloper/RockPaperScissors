using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Narrator
    {
        public void TutorialMessage()
        {
            Console.WriteLine($"r = rock  p = paper s = scissors \n");
        }
        public void UserOptionMessage(RockPaperScisors playerOption)
        {
            Console.WriteLine($"OPCION USUARIO  {playerOption.ToString()}\n");
        }
        public void IAOptionMessage(RockPaperScisors pcOption)
        {
            Console.WriteLine($"OPCION PC  {pcOption.ToString()}\n");
        }
        public void PlayerWinMessage()
        {
            Console.WriteLine("jugador gana\n");
        }
        public void IaWinMessage()
        {
            Console.WriteLine("IA gana\n");
        }
        public void DrawMessage()
        {
            Console.WriteLine("Draw\n");

        }
        public void WinerComprobation(Player player, IA ia)
        {
            if (player.option == RockPaperScisors.Rock && ia.option == RockPaperScisors.Scisors)
            {
                this.PlayerWinMessage();
                player.points++;
                
            }
            else if (player.option == RockPaperScisors.Rock && ia.option == RockPaperScisors.Paper)
            {
                this.IaWinMessage();
                ia.points++;
            }
            else if (player.option == RockPaperScisors.Paper && ia.option == RockPaperScisors.Rock)
            {
                this.PlayerWinMessage();
                player.points++;
                
            }
            else if (player.option == RockPaperScisors.Paper && ia.option == RockPaperScisors.Scisors)
            {
                this.IaWinMessage();
                ia.points++;
                
            }
            else if (player.option == RockPaperScisors.Scisors && ia.option == RockPaperScisors.Paper)
            {
                this.PlayerWinMessage();
                player.points++;
                
            }
            else if (player.option == RockPaperScisors.Scisors && ia.option == RockPaperScisors.Rock)
            {
                this.IaWinMessage();
                ia.points++;
               
            }
            else
            {
                this.DrawMessage();
            }
        }
        public void ShowPoints(int iaPoints, int PlayerPoints)
        {
            Console.WriteLine($"IAPoints : {iaPoints}\n\n" +
                $"PlayerPoints : {PlayerPoints}\n");
        }
        public void WanaPlayMessage()
        {
            Console.WriteLine("¿Quieres seguir jugando s/n");
        }

       
    }
}
