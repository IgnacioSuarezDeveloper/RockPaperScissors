using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class IA
    {
        public int points;

        public RockPaperScisors option;
        public RockPaperScisors ChooseOption(RockPaperScisors[] options)
        {
             option = RockPaperScisors.None;
            int index = RandomNumberGenerator.GetInt32(0, options.Length);
            option = options[index];
            return option;
        }
    }
}
