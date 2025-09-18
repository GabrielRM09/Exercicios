using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            carro.Ligar();
        }
        public class Carro
        {
            public Motor motor;
            public void Ligar()
            {
                Console.WriteLine("motor ligado");
                Motor motor = new Motor();
                motor.Pro();
            }
        }
        public class Motor
        {
            public void Pro()
            {
                Console.WriteLine("O motor está funcionando");
            }
        }


    }
}
