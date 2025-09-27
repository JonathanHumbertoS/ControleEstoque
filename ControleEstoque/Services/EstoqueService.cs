using ControleEstoque.Models;
using ControleEstoque.Repositories;
using System;

namespace ControleEstoque.Services
{
    public class EstoqueService
    {
        private readonly ProdutoRepository _repository;

        public EstoqueService(ProdutoRepository repository)
        {
            _repository = repository;
        }

        public void CadastrarProduto(Produto produto)
        {
            // Lógica de validação pode ser adicionada aqui (ex: nome não pode ser vazio)
            if (string.IsNullOrWhiteSpace(produto.Nome))
            {
                throw new ArgumentException("O nome do produto é obrigatório.");
            }
            _repository.Inserir(produto);
            Console.WriteLine($"Produto '{produto.Nome}' cadastrado com sucesso.");
        }

        public void IncrementarEstoque(int produtoId, int quantidade)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentException("A quantidade de incremento deve ser positiva.");
            }

            var produto = _repository.BuscarPorId(produtoId);
            if (produto == null)
            {
                throw new InvalidOperationException($"Produto com ID {produtoId} não encontrado.");
            }

            int novaQuantidade = produto.Quantidade + quantidade;
            _repository.AtualizarQuantidade(produtoId, novaQuantidade);
            Console.WriteLine($"Estoque incrementado. Novo estoque de '{produto.Nome}': {novaQuantidade}.");
        }

        public void DecrementarEstoque(int produtoId, int quantidade)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentException("A quantidade de decremento deve ser positiva.");
            }

            var produto = _repository.BuscarPorId(produtoId);
            if (produto == null)
            {
                throw new InvalidOperationException($"Produto com ID {produtoId} não encontrado.");
            }

            int novaQuantidade = produto.Quantidade - quantidade;

            // REGRA DE NEGÓCIO: Não permitir estoque negativo
            if (novaQuantidade < 0)
            {
                throw new InvalidOperationException($"A operação falhou. Estoque insuficiente para '{produto.Nome}'. Disponível: {produto.Quantidade}.");
            }

            _repository.AtualizarQuantidade(produtoId, novaQuantidade);
            Console.WriteLine($"Estoque decrementado. Novo estoque de '{produto.Nome}': {novaQuantidade}.");
        }

        public Produto BuscarProduto(int produtoId)
        {
            return _repository.BuscarPorId(produtoId);
        }

        public List<Produto> ListarTodosProdutos()
        {
            return _repository.ListarTodos();
        }
    }
}