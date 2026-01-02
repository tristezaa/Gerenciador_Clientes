using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace GerenciadorClientes
{
    class Program
    {
        [System.Serializable]
        struct Cliente
        {
            public string Nome { get; set; }
            public string Email { get; set; }
            public string CPF { get; set; }
            public string Telefone { get; set; }
        }

        static List<Cliente> clientes = new List<Cliente>();
        enum Menu
        {
            Listagem = 1,
            Adicionar,
            Remover,
            Sair
        }
        static void Main(string[] args)
        {
            Carregar();
            bool escolheuSair = false;
            while (!escolheuSair)
            {
                Console.WriteLine("Bem-vindo ao Gerenciador de Clientes!");
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("1-Listagem\n2-Adicionar\n3-Remover\n4-Sair");
                int opcaoDigitada = int.Parse(Console.ReadLine());
                Menu opcao = (Menu)opcaoDigitada;

                switch (opcao)
                {
                    case Menu.Listagem:                       
                        Listagem();
                        break;
                    case Menu.Adicionar:
                        Adicionar();
                        break;
                    case Menu.Remover:
                        Remover();
                        break;
                    case Menu.Sair:
                        escolheuSair = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;

                }

                Console.ReadLine();
                Console.Clear();

            }
        }

        static void Adicionar()
        {
            Cliente cliente = new Cliente();
            Console.WriteLine("Cadastro de Cliente");
            Console.WriteLine("Informe o nome do cliente: ");
            cliente.Nome = Console.ReadLine();
            Console.WriteLine("Informe o e-mail: ");
            cliente.Email = Console.ReadLine();
            Console.WriteLine("Informe o CPF: ");
            cliente.CPF = Console.ReadLine();
            Console.WriteLine("Informe o telefone: ");
            cliente.Telefone = Console.ReadLine();

            clientes.Add(cliente);
            Salvar();

            Console.WriteLine("Cadastro Concluído");

        }

        static void Listagem()
        {
            if (clientes.Count > 0)
            {
                Console.WriteLine("Lista de Clientes");
                int i = 0;
                foreach (Cliente cliente in clientes)
                {
                    Console.WriteLine($"Id: {i}");
                    Console.WriteLine($"Nome: {cliente.Nome}");
                    Console.WriteLine($"E-mail: {cliente.Email}");
                    Console.WriteLine($"CPF: {cliente.CPF}");
                    Console.WriteLine($"Telefone: {cliente.Telefone}");
                    Console.WriteLine("-------------------------------------");
                    i++;

                }
            }
            else
            {
                Console.WriteLine("Nenhum cliente cadastrado");
            }


        }

        static void Remover()
        {
            Listagem();
            Console.WriteLine("Informe o Id do cliente que deseja remover: ");
            int id = int.Parse(Console.ReadLine());
            if (id >= 0 && id <= clientes.Count)
            {
                clientes.RemoveAt(id);
                Salvar();
                Console.WriteLine("Cliente removido com sucesso.");
            }
            else
            {
                Console.WriteLine("Id inválido.");
            }
            Console.ReadLine();
        }


        static void Salvar()
        {
            string json = JsonSerializer.Serialize(clientes);
            File.WriteAllText("Clientes.json", json);
        }

        static void Carregar()
        {
            if (!File.Exists("Clientes.json"))
            {
                clientes = new List<Cliente>();
                return;
            }

            try
            {
                string json = File.ReadAllText("Clientes.json");
                clientes = JsonSerializer.Deserialize<List<Cliente>>(json);

                if (clientes == null)
                {
                    clientes = new List<Cliente>();
                }
            }
            catch
            {
                clientes = new List<Cliente>();
            }
        }
    }
}