namespace ControleEstoque.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }

        public Produto(string nome, decimal preco, int quantidade)
        {
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }

        public Produto() { } // Construtor necessário para deserialização/busca

        public override string ToString()
        {
            return $"ID: {Id} | Nome: {Nome,-20} | Preço: R${Preco:N2} | Estoque: {Quantidade} und.";
        }
    }
}