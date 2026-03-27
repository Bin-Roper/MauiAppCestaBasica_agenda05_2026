using MauiAppCestaBasica.Database;

namespace MauiAppCestaBasica;

public partial class App : Application
{
    // Tornando Db anulável para satisfazer o compilador ou inicializando no construtor
    public static SQLiteDatabaseHelper? Db { get; private set; }

    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "cestabasica.db3");

        Db = new SQLiteDatabaseHelper(dbPath);

        MainPage = new NavigationPage(new MainPage());
    }
}
