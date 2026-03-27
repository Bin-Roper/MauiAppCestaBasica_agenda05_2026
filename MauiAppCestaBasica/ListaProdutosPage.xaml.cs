using MauiAppCestaBasica.Models;

namespace MauiAppCestaBasica.Views;

public partial class ListaProdutosPage : ContentPage
{
    public ListaProdutosPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (App.Db != null)
        {
            listaProdutos.ItemsSource = await App.Db.GetAllProdutos();
        }
    }

    private async void OnNovoProdutoClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NovoProdutoPage());
    }

    private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Produto produtoSelecionado)
        {
            await Navigation.PushAsync(new NovoProdutoPage(produtoSelecionado));
            ((ListView)sender).SelectedItem = null;
        }
    }
}
