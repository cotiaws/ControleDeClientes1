using ControleDeClientes.Entidades;
using ControleDeClientes.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeClientes.Controladores
{
    public class ControladorCliente
    {
        /*
         * Método para realizar o cadastro do cliente
         */
        public void CadastrarCliente()
        {
            Console.WriteLine("\n*** CADASTRO DE CLIENTES: ***\n");

            //Criando um objeto da classe Cliente
            var cliente = new Cliente();

            //Capturando o nome do cliente
            Console.Write("INFORME O NOME DO CLIENTE......: ");
            cliente.Nome = Console.ReadLine() ?? string.Empty;

            //Capturando o email do cliente
            Console.Write("INFORME O EMAIL DO CLIENTE.....: ");
            cliente.Email = Console.ReadLine() ?? string.Empty;

            //Capturando o telefone do cliente
            Console.Write("INFORME O TELEFONE DO CLIENTE..: ");
            cliente.Telefone = Console.ReadLine() ?? string.Empty;

            //Enviar os dados para gravar em arquivo...
            var clienteRepositorio = new ClienteRepositorio();

            //Salvar os dados do cliente..
            clienteRepositorio.SalvarDados(cliente);

            Console.WriteLine("\nDADOS GRAVADOS COM SUCESSO!");
        }

        /*
         * Método para realizar a consulta dos clientes
         */
        public void ConsultarClientes()
        {
            Console.WriteLine("\n*** CONSULTA DE CLIENTES: ***\n");

            //Criando um objeto da classe de repositório
            var clienteRepositorio = new ClienteRepositorio();

            //Obter os dados do arquivo
            var conteudo = clienteRepositorio.ObterDados();

            //Imprimindo os dados no console
            Console.WriteLine(conteudo);
        }
    }
}
