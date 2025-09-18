using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            livro.L();
        }
        public class Pagina
        {
            public void P()
            {
                Console.WriteLine("Pagina sendo lida");
            }
        }
        public class Livro
        {
            public Pagina pagina;
            public void L()
            {
                Pagina pagina = new Pagina();
                pagina.P();
            }
        }

    }
}
