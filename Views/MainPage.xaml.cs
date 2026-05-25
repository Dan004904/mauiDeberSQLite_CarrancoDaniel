using System;
using System.Collections.Generic;
using System.Text;

namespace mauiDeberSQLite.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void cmdIrPizzas_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PizzaPage());
        }

        private async void cmdIrOrdenes_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new OrdenPage());
        }
    }
}
