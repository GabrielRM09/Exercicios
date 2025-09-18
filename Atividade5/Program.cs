using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jogador jogador = new Jogador();
            Time time = new Time();
            jogador.Nome = "Cristiano Ronaldo";
            jogador.posicao = "Atacante";
            time.NomeTime = "Bota Fogo";
            time.jogador = jogador;
            time.ExibirTime();
        }
        public class Jogador
        {
            public string Nome;
            public string posicao;
        }
        public class Time
        {
            public string NomeTime;
            public Jogador jogador;
            public void ExibirTime()
            {
                Console.WriteLine($"Nome do time: {NomeTime}, Jogador: {jogador.Nome}, Posição: {jogador.posicao}");
            }
        }
    }
}
