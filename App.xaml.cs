using mauiDeberSQLite.Data;
using mauiDeberSQLite.Views;
using Microsoft.Extensions.DependencyInjection;

namespace mauiDeberSQLite
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            DatabaseConfig.InicializarBaseDeDatos();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new MainPage()));
        }
    }
}