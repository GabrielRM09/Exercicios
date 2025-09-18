using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Atividade20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Impressora impressora = new Impressora();
            impressora.cartucho.Usar();
        }
        public class Cartucho
        {
            public void Usar()
            {
                Console.WriteLine("Cartucho em uso");
            }
        }
        public class Impressora
        {
            public Cartucho cartucho;
            public Impressora()
            {
                Cartucho cartucho = new Cartucho();
                cartucho.Usar();

            }
        }
    }
}
