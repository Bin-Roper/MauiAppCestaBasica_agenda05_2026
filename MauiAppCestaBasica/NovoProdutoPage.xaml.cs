using MauiAppCestaBasica.Models;

namespace MauiAppCestaBasica.Views;

public partial class NovoProdutoPage : ContentPage
{
    private Produto? _produto;

    public NovoProdutoPage()
    {
        InitializeComponent();
        Title = "Novo Produto";
    }

    public NovoProdutoPage(Produto produto)
    {
        InitializeComponent();
        _produto = produto;
        Title = "Editar Produto";
        
        txtDescricao.Text = _produto.Descricao;
        txtQuantidade.Text = _produto.Quantidade.ToString();
        txtPreco.Text = _produto.Preco.ToString();
    }

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDescricao.Text) ||
            string.IsNullOrWhiteSpace(txtQuantidade.Text))
        {
            await DisplayAlert("Erro", "Preencha todos os campos obrigatórios.", "OK");
            return;
        }

        if (!int.TryParse(txtQuantidade.Text, out int qtd))
        {
            await DisplayAlert("Erro", "Quantidade deve ser um número inteiro.", "OK");
            return;
        }

        decimal.TryParse(txtPreco.Text, out decimal preco);

        if (_produto == null)
        {
            _produto = new Produto();
        }

        _produto.Descricao = txtDescricao.Text;
        _produto.Quantidade = qtd;
        _produto.Preco = preco;

        if (App.Db == null)
        {
            await DisplayAlert("Erro", "Banco de dados não inicializado.", "OK");
            return;
        }

        if (_produto.Id == 0)
        {
            await App.Db.Insert(_produto);
            await DisplayAlert("Sucesso", "Produto cadastrado!", "OK");
        }
        else
        {
            await App.Db.Update(_produto);
            await DisplayAlert("Sucesso", "Produto atualizado!", "OK");
        }

        await Navigation.PopAsync();
    }
}
