using SQLite;

namespace MauiAppCestaBasica.Models
{
    public class Produto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Descricao { get; set; } = string.Empty;

        public int Quantidade { get; set; }

        public decimal Preco { get; set; }

        // Alias para compatibilidade com partes do código que ainda usam Nome
        [Ignore]
        public string Nome 
        { 
            get => Descricao; 
            set => Descricao = value; 
        }
    }
}
