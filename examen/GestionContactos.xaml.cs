using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace examen
{
    public partial class GestionContactos : ContentPage
    {
        string rutaDB = "Data Source=contactos.db";
        string emailSeleccionado = "";

        public GestionContactos()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarLista();
        }
        private void CargarLista()
        {
            ListaContactos.ItemsSource = null;
            var listaFinal = new List<Contacto>();
            using (var conn = new SqliteConnection(rutaDB))
            {
                conn.Open();

                using (var cmd = new SqliteCommand("SELECT nombre, telefono, email FROM contactos ORDER BY nombre", conn))
                using (var lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        listaFinal.Add(new Contacto
                        {
                            nombre = lector.GetString(0),
                            telefono = lector.GetString(1),
                            email = lector.GetString(2)
                        });
                    }
                }
                conn.Close();
            }
            ListaContactos.ItemsSource = listaFinal;
        }
        private void AlTocarContacto(object sender, ItemTappedEventArgs e)
        {
            if (e.Item is Contacto c)
            {
                emailSeleccionado = c.email;
            }
        }
        private async void ClickAñadir(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AñadirContacto());
        }

        private async void ClickModificar(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(emailSeleccionado)) return;
            await Navigation.PushAsync(new ModificarContacto(emailSeleccionado));
        }
        private async void ClickBorrar(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(emailSeleccionado)) return;
            bool confirmar = await DisplayAlert("Confirmación",
                $"¿Eliminar contacto con correo:\n{emailSeleccionado}?", "Sí, Borrar", "Cancelar");

            if (confirmar)
            {
                using (var conn = new SqliteConnection(rutaDB))
                {
                    conn.Open();
                    using (var cmd = new SqliteCommand("DELETE FROM contactos WHERE email=@mail", conn))
                    {
                        cmd.Parameters.AddWithValue("@mail", emailSeleccionado);
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
                CargarLista();
                emailSeleccionado = "";
            }
        }

    }
}
