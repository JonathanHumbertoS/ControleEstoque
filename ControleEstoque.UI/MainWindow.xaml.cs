using ControleEstoque.Controllers;
using ControleEstoque.Models;
using ControleEstoque.Repositories;
using ControleEstoque.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace ControleEstoque.UI
{
    // A View, que contém o Controller e a lógica de UI
    public partial class MainWindow : Window
    {
        // Declaração do Controller (o intermediário MVC)
        private readonly EstoqueController _controller;

        public MainWindow()
        {
            InitializeComponent();

            // 1. Inicializa as camadas de Lógica (Model/Service/Repository)
            var repository = new ProdutoRepository();
            var service = new EstoqueService(repository);

            // 2. Inicializa o Controller
            _controller = new EstoqueController(service);

            // 3. Carrega os dados na tela ao iniciar
            CarregarDadosNaGrade();
        }

        // --- Método Auxiliar para Atualizar o DataGrid ---
        private void CarregarDadosNaGrade()
        {
            // O Controller busca os dados
            var produtos = _controller.ListarProdutos();

            // A View atualiza o DataGrid
            dataGridProdutos.ItemsSource = produtos;
            // É bom forçar a atualização dos itens, caso a lista já tenha sido carregada
            dataGridProdutos.Items.Refresh();
        }

        // --- 1. EVENTO DE CADASTRO (Botão "Cadastrar") ---
        private void CadastrarButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Coleta os dados dos TextBoxes da View
                string nome = txtNome.Text;
                // Tenta converter o preço, usando CultureInfo para evitar problemas de vírgula/ponto
                decimal preco = decimal.Parse(txtPreco.Text, System.Globalization.CultureInfo.InvariantCulture);

                // O cadastro inicial é sempre com 0 unidades (se o usuário não inserir)
                var novoProduto = new Produto(nome, preco, 0);

                // Chama o Controller para executar a ação no Serviço
                _controller.CadastrarNovoProduto(novoProduto);

                MessageBox.Show($"Produto '{nome}' cadastrado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                // Limpa os campos e atualiza a lista
                txtNome.Text = string.Empty;
                txtPreco.Text = string.Empty;
                CarregarDadosNaGrade();
            }
            catch (FormatException)
            {
                MessageBox.Show("Erro de formato. Verifique se o Preço é um número válido (ex: 19.99).", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERRO ao cadastrar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- 2. EVENTO DE MOVIMENTAÇÃO (Botões "Incrementar" e "Decrementar") ---
        private void MoverEstoqueButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. A View verifica se um produto foi selecionado na grade
            if (dataGridProdutos.SelectedItem is Produto produtoSelecionado)
            {
                // 2. A View coleta a quantidade e verifica a validade
                if (!int.TryParse(txtQuantidadeMover.Text, out int quantidade) || quantidade <= 0)
                {
                    MessageBox.Show("Por favor, insira uma quantidade válida e positiva.", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 3. A View determina se é Incremento ou Decremento
                Button botao = (Button)sender;
                bool isIncremento = (string)botao.Tag == "Incrementar";
                string acao = isIncremento ? "Incremento" : "Decremento";

                try
                {
                    // 4. A View chama o Controller para realizar a operação
                    _controller.MoverEstoque(produtoSelecionado.Id, quantidade, isIncremento);

                    MessageBox.Show($"{acao} realizado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                    // 5. A View se atualiza
                    txtQuantidadeMover.Text = string.Empty;
                    CarregarDadosNaGrade();
                }
                catch (InvalidOperationException ex)
                {
                    // Captura erros de lógica do Service (ex: estoque insuficiente)
                    MessageBox.Show(ex.Message, $"Erro de {acao}", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ERRO: {ex.Message}", $"Erro durante o {acao}", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecione um produto na lista para mover o estoque.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}