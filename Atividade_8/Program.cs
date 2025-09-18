using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_8
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Carro carro = new Carro();
            Motorista motorista = new Motorista();
            carro.Modelo = "Toyota Corolla";
            motorista.Nome = "Lucas";
            motorista.Cnh = "123456789";
            carro.motorista = motorista;
            carro.ExibirCarro();
        }
        public class Motorista
        {
            public string Nome;
            public string Cnh;
        }

        public class Carro
        {
            public string Modelo;
            public Motorista motorista;
            public void ExibirCarro()
            {
                Console.WriteLine($"Modelo do Carro: {Modelo}, Motorista: {motorista.Nome}, CNH: {motorista.Cnh}");
            }

        }
    }
}
