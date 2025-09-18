using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empresa empresa = new Empresa();
            Funcionario funcionario = new Funcionario();
            empresa.NomeEmpresa = "Tech Solutions";
            funcionario.NomeFuncionario = "João";
            funcionario.Cargo = "Desenvolvedor";
            empresa.funcionario = funcionario;
            empresa.ExibirEmpresa();
        }
        public class Empresa 
        {
            public string NomeEmpresa;
            public Funcionario funcionario;
            public void ExibirEmpresa()
            {
                Console.WriteLine($"Nome da Empresa: {NomeEmpresa}, Funcionário: {funcionario.NomeFuncionario}, Cargo: {funcionario.Cargo}");
            }
        }
        public class Funcionario
        {
            public string NomeFuncionario;
            public string Cargo;
        }
    }
}
