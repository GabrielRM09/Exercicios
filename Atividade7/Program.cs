using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aluno aluno = new Aluno();
            Curso curso = new Curso();
            aluno.Nome = "Pedro";
            aluno.Matricula = "2025001";
            curso.NomeCurso = "Engenharia de Software";
            curso.aluno = aluno;
            curso.ExibirCurso();
        }
        public class Aluno
        {
            public string Nome;
            public string Matricula;
        }
        public class Curso
        {
            public string NomeCurso;
            public Aluno aluno;
            public void ExibirCurso()
            {
                Console.WriteLine($"Nome do Curso: {NomeCurso}, Aluno: {aluno.Nome}, Matrícula: {aluno.Matricula}");
            }
        }
    }
}
