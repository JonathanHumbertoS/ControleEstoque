using ControleEstoque.Models;
using ControleEstoque.Services;
using System.Collections.Generic;

namespace ControleEstoque.Controllers
{
    public class EstoqueController
    {
        // 1. O Controller precisa de uma instância do Serviço (Lógica de Negócio)
        private readonly EstoqueService _estoqueService;

        // 2. O construtor recebe o Serviço na inicialização
        public EstoqueController(EstoqueService estoqueService)
        {
            _estoqueService = estoqueService;
        }

        // 3. Método para Cadastrar Produto
        //    -> Recebe um objeto Produto da View
        //    -> Passa esse objeto diretamente para o Serviço
        public void CadastrarNovoProduto(Produto produto)
        {
            _estoqueService.CadastrarProduto(produto);
        }

        // 4. Método para Mover Estoque (Incremento ou Decremento)
        //    -> Recebe o ID, a quantidade e uma flag (isIncremento) da View
        public void MoverEstoque(int produtoId, int quantidade, bool isIncremento)
        {
            if (isIncremento)
            {
                // Chama a regra de negócio de Incrementar
                _estoqueService.IncrementarEstoque(produtoId, quantidade);
            }
            else
            {
                // Chama a regra de negócio de Decrementar (que verifica se o estoque é suficiente)
                _estoqueService.DecrementarEstoque(produtoId, quantidade);
            }
        }

        // 5. Método para Listar Produtos
        //    -> Pede a lista ao Serviço e a retorna para a View
        public List<Produto> ListarProdutos()
        {
            return _estoqueService.ListarTodosProdutos();
        }

        // 6. Método para Buscar um Produto específico
        public Produto BuscarProdutoPorId(int id)
        {
            return _estoqueService.BuscarProduto(id);
        }
    }
}
