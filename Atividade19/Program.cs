using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aviao aviao = new Aviao();
            aviao.Decolar();
        }
        public class PilotoAutomatico
        {
            public void Ativar()
            {
                Console.WriteLine("Piloto automático ativado");
            }
        }
        public class Aviao
        {
            public PilotoAutomatico pilotoautomatico;
            public void Decolar()
            {
                PilotoAutomatico pilotoautomatico = new PilotoAutomatico();
                pilotoautomatico.Ativar();
            }
        }
    }
}
