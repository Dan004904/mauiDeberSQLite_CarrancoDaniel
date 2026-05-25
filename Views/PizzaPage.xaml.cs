using System;
using System.Collections.Generic;
using System.Text;
using mauiDeberSQLite.Data;
using mauiDeberSQLite.Models;

namespace mauiDeberSQLite
{
    public partial class PizzaPage : ContentPage
    {
        private PizzaRepository pizzaRepo;

        public PizzaPage()
        {
            InitializeComponent();
            pizzaRepo = new PizzaRepository();
        }

        private async void cmdCrear_Clicked(object sender, EventArgs e)
        {
            pizzaRepo.Create(int.Parse(txtId.Text), txtNombre.Text, txtTamano.Text, double.Parse(txtPrecio.Text));
            await DisplayAlertAsync("Éxito", "Pizza creada", "OK");
        }

        private async void cmdLeer_Clicked(object sender, EventArgs e)
        {
            var pizza = pizzaRepo.Read(int.Parse(txtId.Text));
            if (pizza != null)
            {
                txtNombre.Text = pizza.Nombre;
                txtTamano.Text = pizza.Tamano;
                txtPrecio.Text = pizza.Precio.ToString();
            }
            else
            {
                await DisplayAlertAsync("Error", "Pizza no encontrada", "OK");
            }
        }

        private async void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            pizzaRepo.Update(int.Parse(txtId.Text), txtNombre.Text, txtTamano.Text, double.Parse(txtPrecio.Text));
            await DisplayAlertAsync("Éxito", "Pizza actualizada", "OK");
        }

        private async void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            pizzaRepo.Delete(int.Parse(txtId.Text));
            await DisplayAlertAsync("Éxito", "Pizza eliminada", "OK");
            txtId.Text = ""; txtNombre.Text = ""; txtTamano.Text = ""; txtPrecio.Text = "";
        }
    }
}
