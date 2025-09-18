using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Filme filme = new Filme();
            Diretor diretor = new Diretor();
            filme.Titulo = "Inception";
            diretor.Nome = "Christopher Nolan";
            diretor.Nacionalidade = "Americano";
            filme.diretor = diretor;
            filme.ExibirFilme();
        }
        public class Diretor
        {
            public string Nome;
            public string Nacionalidade;
        }
        public class Filme
        {
            public string Titulo;
            public Diretor diretor;
            public void ExibirFilme()
            {
                Console.WriteLine($"O titulo do filme é {Titulo}, diretor: {diretor.Nome} de nacionalidade {diretor.Nacionalidade}");
            }
        }

    }
}
