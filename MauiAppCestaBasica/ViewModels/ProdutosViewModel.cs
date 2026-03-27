using System.Collections.ObjectModel;
using MauiAppCestaBasica.Models;

namespace MauiAppCestaBasica.ViewModels;

public class ProdutosViewModel : BindableObject
{
    public ObservableCollection<Produto> ProdutosExibidos { get; set; } = new();
    private List<Produto> _todosProdutos = new();

    public async Task AtualizarDados()
    {
        try 
        {
            // Usando App.Db conforme definido em App.xaml.cs
            var produtosDoBanco = await App.Db.GetAll(); 
            _todosProdutos = produtosDoBanco.ToList();
            
            ExibirLista(_todosProdutos);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao atualizar: {ex.Message}");
        }
    }

    public void FiltrarProdutos(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            ExibirLista(_todosProdutos);
        }
        else
        {
            var filtrados = _todosProdutos
                .Where(p => p.Nome != null && 
                            p.Nome.ToLower().Contains(texto.ToLower()))
                .ToList();
            ExibirLista(filtrados);
        }
    }

    private void ExibirLista(List<Produto> lista)
    {
        ProdutosExibidos.Clear();
        foreach (var p in lista)
        {
            ProdutosExibidos.Add(p);
        }
    }
}
