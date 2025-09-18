using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Autor autor = new Autor();
            Livro livro = new Livro();
            livro.Titulo = "O Senhor dos Anéis";
            autor.Nome = "J.R.R. Tolkien";
            autor.Nacionalidade = "Inglês";
            livro.autor = autor;
            livro.ExibirLivro();

        }
        public class Autor
        {
            public string Nome;
            public string Nacionalidade;
        }
        public class Livro
        {
            public string Titulo;
            public Autor autor;
            public void ExibirLivro()
            {
                Console.WriteLine($"O titulo do livro é {Titulo}, altor: {autor.Nome} de nacionalidade {autor.Nacionalidade}");
            }
        }

    }
}
