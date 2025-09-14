using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_MVC_Restaurante
{
    class Program
    {
        static void Main(string[] args)
        {
            Restaurante restaurante = new Restaurante();
            bool continuar = true;

            while (continuar)
            {
                // Mostrar menu
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("1 - Criar novo pedido");
                Console.WriteLine("2 - Adicionar item ao pedido");
                Console.WriteLine("3 - Remover item do pedido");
                Console.WriteLine("4 - Consultar pedido");
                Console.WriteLine("5 - Cancelar pedido");
                Console.WriteLine("6 - Listar todos os pedidos");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "0":
                        continuar = false;
                        Console.WriteLine("Saindo do sistema...");
                        break;

                    case "1": // Criar novo pedido
                        Console.Write("Digite o nome do cliente: ");
                        string nomeCliente = Console.ReadLine();
                        Pedido novo = new Pedido(0, nomeCliente);

                        if (restaurante.novoPedido(novo))
                            Console.WriteLine($"Pedido criado! ID: {novo.Id}");
                        else
                            Console.WriteLine("Não é possível criar mais pedidos.");
                        break;

                    case "2": // Adicionar item
                        Console.Write("Digite o ID do pedido: ");
                        int idAdicionar = int.Parse(Console.ReadLine());
                        Pedido pedidoAdd = restaurante.buscarPedido(new Pedido { Id = idAdicionar });

                        if (pedidoAdd != null)
                        {
                            if (pedidoAdd.Itens.Length >= 10)
                            {
                                Console.WriteLine("Não é possível adicionar mais itens.");
                                break;
                            }

                            Console.Write("Descrição do item: ");
                            string desc = Console.ReadLine();
                            Console.Write("Preço do item: ");
                            double preco = double.Parse(Console.ReadLine());

                            Item item = new Item(0, desc, preco);

                            if (pedidoAdd.adicionarItem(item))
                                Console.WriteLine("Item adicionado com sucesso!");
                            else
                                Console.WriteLine("Erro ao adicionar item.");
                        }
                        else
                        {
                            Console.WriteLine("Pedido não encontrado.");
                        }
                        break;

                    case "3": // Remover item
                        Console.Write("Digite o ID do pedido: ");
                        int idRemover = int.Parse(Console.ReadLine());
                        Pedido pedidoRemover = restaurante.buscarPedido(new Pedido { Id = idRemover });

                        if (pedidoRemover != null)
                        {
                            Console.Write("Digite a descrição do item a remover: ");
                            string descRemover = Console.ReadLine();

                            Item itemRemover = null;
                            foreach (var it in pedidoRemover.Itens)
                            {
                                if (it != null && it.Descricao == descRemover)
                                {
                                    itemRemover = it;
                                    break;
                                }
                            }

                            if (itemRemover != null && pedidoRemover.removerItem(itemRemover))
                                Console.WriteLine("Item removido com sucesso!");
                            else
                                Console.WriteLine("Item não encontrado.");
                        }
                        else
                        {
                            Console.WriteLine("Pedido não encontrado.");
                        }
                        break;

                    case "4": // Consultar pedido
                        Console.Write("Digite o ID do pedido: ");
                        int idConsultar = int.Parse(Console.ReadLine());
                        Pedido pedidoConsulta = restaurante.buscarPedido(new Pedido { Id = idConsultar });

                        if (pedidoConsulta != null)
                            Console.WriteLine(pedidoConsulta.dadosDoPedido());
                        else
                            Console.WriteLine("Pedido não encontrado.");
                        break;

                    case "5": // Cancelar pedido
                        Console.Write("Digite o ID do pedido: ");
                        int idCancelar = int.Parse(Console.ReadLine());
                        Pedido pedidoCancelar = restaurante.buscarPedido(new Pedido { Id = idCancelar });

                        if (pedidoCancelar != null && restaurante.cancelarPedido(pedidoCancelar))
                            Console.WriteLine("Pedido cancelado com sucesso!");
                        else
                            Console.WriteLine("Pedido não encontrado.");
                        break;

                    case "6": // Listar todos os pedidos
                        double somaGeral = 0;
                        Console.WriteLine("\n===== HISTÓRICO DE PEDIDOS =====");
                        foreach (var p in restaurante.Pedidos)
                        {
                            if (p != null)
                            {
                                Console.WriteLine(p.dadosDoPedido());
                                somaGeral += p.calcularTotal();
                            }
                        }
                        Console.WriteLine($"Soma total do dia: {somaGeral}");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }
    }
}
