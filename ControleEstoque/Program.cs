using ControleEstoque.Models;
using ControleEstoque.Repositories;
using ControleEstoque.Services;
using System;

namespace ControleEstoque
{
    class Program
    {
        static EstoqueService _estoqueService;

        static void Main(string[] args)
        {
            // Inicializa as camadas
            var repository = new ProdutoRepository();
            _estoqueService = new EstoqueService(repository);

            Console.WriteLine("--- SISTEMA DE CONTROLE DE ESTOQUE ---");

            MenuPrincipal();
        }

        static void MenuPrincipal()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\nEscolha uma opção:");
                Console.WriteLine("1. Cadastrar Novo Produto");
                Console.WriteLine("2. Listar Produtos");
                Console.WriteLine("3. Incrementar Estoque");
                Console.WriteLine("4. Decrementar Estoque");
                Console.WriteLine("0. Sair");
                Console.Write("Opção: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    try
                    {
                        switch (choice)
                        {
                            case 1: CadastrarProduto(); break;
                            case 2: ListarProdutos(); break;
                            case 3: MoverEstoque(true); break; // true = Incrementar
                            case 4: MoverEstoque(false); break; // false = Decrementar
                            case 0: running = false; break;
                            default: Console.WriteLine("Opção inválida. Tente novamente."); break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"ERRO: {ex.Message}");
                        Console.ResetColor();
                    }
                }
            }
            Console.WriteLine("Sistema encerrado.");
        }

        static void CadastrarProduto()
        {
            Console.WriteLine("\n--- NOVO PRODUTO ---");
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Preço: R$");
            decimal preco = decimal.Parse(Console.ReadLine());

            Console.Write("Quantidade Inicial: ");
            int quantidade = int.Parse(Console.ReadLine());

            var produto = new Produto(nome, preco, quantidade);
            _estoqueService.CadastrarProduto(produto);
        }

        static void ListarProdutos()
        {
            Console.WriteLine("\n--- PRODUTOS EM ESTOQUE ---");
            var produtos = _estoqueService.ListarTodosProdutos();

            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado.");
                return;
            }

            foreach (var p in produtos)
            {
                Console.WriteLine(p);
            }
        }

        static void MoverEstoque(bool isIncremento)
        {
            string operacao = isIncremento ? "INCREMENTO" : "DECREMENTO";
            Console.WriteLine($"\n--- {operacao} DE ESTOQUE ---");

            Console.Write("ID do Produto: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            var produto = _estoqueService.BuscarProduto(id);
            if (produto == null)
            {
                Console.WriteLine($"Produto com ID {id} não encontrado.");
                return;
            }
            Console.WriteLine($"Produto Selecionado: {produto.Nome}. Estoque Atual: {produto.Quantidade}");

            Console.Write("Quantidade a mover: ");
            if (!int.TryParse(Console.ReadLine(), out int quantidade)) return;

            if (isIncremento)
            {
                _estoqueService.IncrementarEstoque(id, quantidade);
            }
            else
            {
                _estoqueService.DecrementarEstoque(id, quantidade);
            }
        }
    }
}