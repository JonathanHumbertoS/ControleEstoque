using ControleEstoque.Models;
using Npgsql; // Usando o driver Npgsql
using System.Collections.Generic;

namespace ControleEstoque.Repositories
{
    public class ProdutoRepository
    {
        // 🚨 ATENÇÃO: SUBSTITUA COM SUAS CREDENCIAIS DO POSTGRESQL 🚨
        private const string ConnectionString =
    "Host=localhost;Port=5432;Username=postgres;Password=201601;Database=estoque_db";

        public ProdutoRepository()
        {
            // Não é necessário criar a tabela aqui, pois fizemos isso no pgAdmin 4.
            // Apenas garantimos que o driver está sendo usado corretamente.
        }

        // --- MÉTODO INSERIR ---
        public void Inserir(Produto produto)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand(
                    // O PostgreSQL retorna o ID gerado pelo 'SERIAL' com RETURNING
                    @"INSERT INTO produto (nome, preco, quantidade) 
                      VALUES (@nome, @preco, @quantidade) RETURNING id_produto",
                    connection);

                command.Parameters.AddWithValue("nome", produto.Nome);
                command.Parameters.AddWithValue("preco", produto.Preco);
                command.Parameters.AddWithValue("quantidade", produto.Quantidade);

                // Executa e lê o novo ID (opcional, mas bom para confirmar)
                produto.Id = (int)command.ExecuteScalar();
            }
        }

        // --- MÉTODO BUSCAR POR ID ---
        public Produto BuscarPorId(int id)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("SELECT id_produto, nome, preco, quantidade FROM produto WHERE id_produto = @id", connection);
                command.Parameters.AddWithValue("id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Produto
                        {
                            Id = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Preco = reader.GetDecimal(2),
                            Quantidade = reader.GetInt32(3)
                        };
                    }
                }
            }
            return null;
        }

        // --- MÉTODO ATUALIZAR QUANTIDADE ---
        public void AtualizarQuantidade(int id, int novaQuantidade)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("UPDATE produto SET quantidade = @novaQtde WHERE id_produto = @id", connection);

                command.Parameters.AddWithValue("novaQtde", novaQuantidade);
                command.Parameters.AddWithValue("id", id);

                command.ExecuteNonQuery();
            }
        }

        // --- MÉTODO LISTAR TODOS ---
        public List<Produto> ListarTodos()
        {
            // Implementação com NpgsqlReader...
            var produtos = new List<Produto>();
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("SELECT id_produto, nome, preco, quantidade FROM produto ORDER BY id_produto", connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        produtos.Add(new Produto
                        {
                            Id = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Preco = reader.GetDecimal(2),
                            Quantidade = reader.GetInt32(3)
                        });
                    }
                }
            }
            return produtos;
        }
    }
}