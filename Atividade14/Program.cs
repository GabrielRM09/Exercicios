using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Escola escola = new Escola();
            escola.IniciarAula();
        }
        public class SaladeAula
        {
            public void SlA()
            {
                Console.WriteLine("Sala de aula aberta");
            }
        }
        public class Escola
        {
            public SaladeAula saladeaula;
            public void IniciarAula()
            {
                SaladeAula saladeaula = new SaladeAula();
                saladeaula.SlA();
            }
        }
    }
}
