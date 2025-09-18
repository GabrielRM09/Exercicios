using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Restaurante restaurante = new Restaurante();
            restaurante.ServirCliente();
        }
        public class  Cozinha
        {
            public void PrepararComida()
            {
                Console.WriteLine("Comida sendo preparada");
            }
        }
        public class Restaurante
        {
            public void ServirCliente()
            {
                Cozinha cozinha = new Cozinha();
                cozinha.PrepararComida();
            }
            

        }
    }
}
