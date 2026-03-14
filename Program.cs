using System.Security.Cryptography;

namespace ConsoleApp2
{
    public enum RockPaperScisors
    {
        Rock,
        Paper,
        Scisors,
        None
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables.
            RockPaperScisors[] options = new RockPaperScisors[] { RockPaperScisors.Paper, RockPaperScisors.Rock, RockPaperScisors.Scisors };
            Narrator narrator = new Narrator();
            Player player = new Player() { points = 0 };
            IA ia = new IA() { points = 0 };

            bool exit = false;
            while (!exit)
            {

                //como jugar?
                narrator.TutorialMessage();

                //usuario elige opcion.
                narrator.UserOptionMessage(player.ChooseOption());

                //ordenador elige opcion random.
                narrator.IAOptionMessage(ia.ChooseOption(options));

                //se comprueba quien ha ganado.
                narrator.WinerComprobation(player,ia);

                //mostrar puntuacion.
                narrator.ShowPoints(ia.points, player.points);
                
                //denteniene el flujo hasta pulsar tecla.
                Console.ReadLine();

                //¿Quieres seguir jugando?.
                player.ContinuePlaying(ref exit, narrator);

                //limpiar consola.
                Console.Clear();
            }
        }
    }
}
