using mauiDeberSQLite.Data;
using mauiDeberSQLite.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace mauiDeberSQLite
{
    public partial class OrdenPage : ContentPage
    {
        private OrdenRepository ordenRepo;
        private PizzaRepository pizzaRepo;
        private ObservableCollection<OrdenDetalle> detallesTemporales;

        public OrdenPage()
        {
            InitializeComponent();

            ordenRepo = new OrdenRepository();
            pizzaRepo = new PizzaRepository();

            detallesTemporales = new ObservableCollection<OrdenDetalle>();
            listaDetalles.ItemsSource = detallesTemporales;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            pickerPizzas.ItemsSource = pizzaRepo.ReadAll();
        }

        private async void cmdAgregarDetalle_Clicked(object sender, EventArgs e)
        {
            var pizzaSeleccionada = (Pizza)pickerPizzas.SelectedItem;
            if (pizzaSeleccionada == null || string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                await DisplayAlertAsync("Aviso", "Seleccione una pizza y cantidad", "OK");
                return;
            }

            detallesTemporales.Add(new OrdenDetalle
            {
                PizzaId = pizzaSeleccionada.Id,
                NombrePizza = pizzaSeleccionada.Nombre,
                Cantidad = int.Parse(txtCantidad.Text)
            });

            txtCantidad.Text = "";
            pickerPizzas.SelectedItem = null;
        }

        private async void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (detallesTemporales.Count == 0)
                {
                    await DisplayAlertAsync("Aviso", "Debe agregar al menos una pizza a la orden.", "OK");
                    return;
                }

                ordenRepo.Create(
                    int.Parse(txtIdOrden.Text),
                    txtCliente.Text,
                    txtDireccion.Text,
                    txtFecha.Text,
                    detallesTemporales.ToList()
                );

                await DisplayAlertAsync("Éxito", "Orden creada con sus pizzas", "OK");
                Limpiar();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        private async void cmdLeer_Clicked(object sender, EventArgs e)
        {
            var orden = ordenRepo.Read(int.Parse(txtIdOrden.Text));
            if (orden != null)
            {
                txtCliente.Text = orden.Cliente;
                txtDireccion.Text = orden.Direccion;
                txtFecha.Text = orden.Fecha;

                detallesTemporales.Clear();
                foreach (var d in orden.Detalles)
                {
                    detallesTemporales.Add(d);
                }
            }
            else
            {
                await DisplayAlertAsync("Aviso", "Orden no encontrada", "OK");
            }
        }

        private async void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (detallesTemporales.Count == 0)
                {
                    await DisplayAlertAsync("Aviso", "La orden debe tener al menos una pizza.", "OK");
                    return;
                }

                ordenRepo.Update(
                    int.Parse(txtIdOrden.Text),
                    txtCliente.Text,
                    txtDireccion.Text,
                    txtFecha.Text,
                    detallesTemporales.ToList()
                );

                await DisplayAlertAsync("Éxito", "Orden y pizzas actualizadas correctamente.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        private async void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                ordenRepo.Delete(int.Parse(txtIdOrden.Text));
                await DisplayAlertAsync("Éxito", "Orden eliminada", "OK");
                Limpiar();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        private void Limpiar()
        {
            txtIdOrden.Text = "";
            txtCliente.Text = "";
            txtDireccion.Text = "";
            txtFecha.Text = "";
            detallesTemporales.Clear();
        }
    }
}