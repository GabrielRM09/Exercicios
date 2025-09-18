using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Disciplina disciplina = new Disciplina();
            Professor professor = new Professor();
            professor.Nome = "João";
            professor.Especialidade = "Matemática";
            disciplina.NomeDisciplina = "Cálculo";
            disciplina.EDisciplina();
        }
        public class Professor
        {
            public string Nome;
            public string Especialidade;

        } 
        public class Disciplina
        {
            public string NomeDisciplina;
            public Professor professor;
            public void EDisciplina()
            {
                Console.WriteLine($"Nome Professor:{professor.Nome}\nEspecialidade:{professor.Especialidade}\nNome da diciplina:{NomeDisciplina}");
            }
        }
    }
}
