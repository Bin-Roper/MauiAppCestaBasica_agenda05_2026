using MauiAppCestaBasica.Models;
using MauiAppCestaBasica.ViewModels;
using MauiAppCestaBasica.Views;

namespace MauiAppCestaBasica;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnNovoClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NovoProdutoPage());
    }

    private void OnProcurarClicked(object sender, EventArgs e)
    {
        searchBar.IsVisible = !searchBar.IsVisible;
        listaProdutos.IsVisible = true;
        lblAviso.IsVisible = false;

        if (BindingContext is ProdutosViewModel vm)
        {
            _ = vm.AtualizarDados();
        }
    }

    private async void OnSalvarAlteracoesClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Salvar", "As alterações foram salvas no banco de dados.", "OK");
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        if (BindingContext is ProdutosViewModel vm)
        {
            vm.FiltrarProdutos(e.NewTextValue);
        }
    }

    // Funcionalidade: Navegação ao tocar no item da ListView
    private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Produto produtoSelecionado)
        {
            await Navigation.PushAsync(new NovoProdutoPage(produtoSelecionado));
            
            // Deselecionar o item para permitir clicar novamente
            ((ListView)sender).SelectedItem = null;
        }
    }

    // Funcionalidade: ContextAction - Editar (deslizar ou pressionar)
    private async void OnContextEditarClicked(object sender, EventArgs e)
    {
        if (sender is MenuItem menuItem && menuItem.CommandParameter is Produto produto)
        {
            await Navigation.PushAsync(new NovoProdutoPage(produto));
        }
    }

    // Funcionalidade: ContextAction - Apagar (deslizar ou pressionar)
    private async void OnContextApagarClicked(object sender, EventArgs e)
    {
        if (sender is MenuItem menuItem && menuItem.CommandParameter is Produto produto)
        {
            bool confirm = await DisplayAlert("Confirmação", 
                                            $"Deseja realmente remover '{produto.Descricao}' da sua lista?", 
                                            "Sim, Apagar", "Cancelar");
            
            if (confirm)
            {
                if (App.Db != null)
                {
                    await App.Db.DeleteProduto(produto);
                    
                    if (BindingContext is ProdutosViewModel vm)
                    {
                        await vm.AtualizarDados();
                    }
                }
            }
        }
    }
}
