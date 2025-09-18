using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cantor cantor = new Cantor();
            Musica musica = new Musica();
            musica.Titulo = "Da ponte pra ca";
            cantor.Nome = "Gustavo Lima";
            cantor.EstiloMusical = "Sertanejo";
            musica.cantor = cantor;
            musica.ExibirMusica();
        }
        public class Cantor
        {
            public string Nome;
            public string EstiloMusical;
        }
        public class Musica
        {
            public string Titulo;
            public Cantor cantor;
            public void ExibirMusica()
            {
                Console.WriteLine($"O titulo da música é {Titulo}, cantor: {cantor.Nome} de estilo musical {cantor.EstiloMusical}");
            }
        }
    }
}
