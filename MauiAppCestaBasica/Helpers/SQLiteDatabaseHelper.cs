using SQLite;
using MauiAppCestaBasica.Models;

namespace MauiAppCestaBasica.Database
{
    public class SQLiteDatabaseHelper
    {
        private readonly SQLiteAsyncConnection _connection;

        public SQLiteDatabaseHelper(string dbPath)
        {
            _connection = new SQLiteAsyncConnection(dbPath);
            _connection.CreateTableAsync<Produto>().Wait();
        }

        public Task<int> Insert(Produto p)
        {
            return _connection.InsertAsync(p);
        }

        public Task<int> Update(Produto p)
        {
            return _connection.UpdateAsync(p);
        }

        public Task<int> Delete(int id)
        {
            return _connection.Table<Produto>().DeleteAsync(i => i.Id == id);
        }

        public Task<List<Produto>> GetAll()
        {
            return _connection.Table<Produto>().ToListAsync();
        }

        public Task<List<Produto>> Search(string q)
        {
            return _connection.Table<Produto>().Where(i => i.Descricao.Contains(q)).ToListAsync();
        }

        // Métodos de compatibilidade
        public Task<List<Produto>> GetAllProdutos() => GetAll();
        public Task<List<Produto>> GetProdutosAsync() => GetAll();
        public Task<int> DeleteProduto(Produto p) => _connection.DeleteAsync(p);
    }
}
