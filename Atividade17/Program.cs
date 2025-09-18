using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TV tv = new TV();
            tv.LigarTV();
        }
        public class ControleRemoto
        {
            public void AumentarVolume()
            {
                Console.WriteLine("A tv foi ligada pelo controle");
            }
        }
        public class TV
        {
            public ControleRemoto controleRemoto;
            public void LigarTV()
            {
                ControleRemoto controleRemoto = new ControleRemoto();
                controleRemoto.AumentarVolume();
            }
        }
    }
}
