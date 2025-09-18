using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Telefone telefone = new Telefone();
            telefone.Tel();
        }
        public class Chip
        {
            public void C()
            {
                Console.WriteLine("Chip Ativado");
            }
        }
        public class Telefone
        {
            public Chip chip;
            public void Tel()
            {
                Chip chip = new Chip();
                chip.C();
            }
        }
    }
}
