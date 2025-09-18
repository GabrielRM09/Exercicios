using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Medico medico = new Medico();
            Paciente paciente = new Paciente();
            medico.Nome = "Dr Silva";
            medico.Especialidade = "Cardiologia";
            paciente.NomePaciente = "Ana";
            paciente.medico = medico;
            paciente.ExibirPaciente();
        }
        public class Medico
        {
            public string Nome;
            public string Especialidade;
            public void ExibirMedico()
            {
                Console.WriteLine($"Nome do Médico: {Nome}, Especialidade: {Especialidade}");
            }
        }
        public class Paciente
        {
            public string NomePaciente;
            public Medico medico;
            public void ExibirPaciente()
            {
                Console.WriteLine($"Nome do Paciente: {NomePaciente}, Médico: {medico.Nome}, Especialidade: {medico.Especialidade}");
            }
        }
    }
}
