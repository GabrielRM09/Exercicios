using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente();
            Pedido pedido = new Pedido();
            cliente.Nome = "Maria";
            cliente.Cpf = "123.456.789-00";
            pedido.NumeroPedido = 1;
            pedido.cliente = cliente;
            pedido.ExibirPedido();
        }
        public class Cliente
        {
            public string Nome;
            public string Cpf;

        }
        public class Pedido
        {
            public int NumeroPedido;
            public Cliente cliente;
            public void ExibirPedido()
            {
                Console.WriteLine($"Número do pedido: {NumeroPedido}, Cliente: {cliente.Nome}, CPF: {cliente.Cpf}");
            }
        }
    }
}
