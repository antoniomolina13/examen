using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace examen
{
    public partial class ModificarContacto : ContentPage
    {
        string rutaDB = "Data Source=contactos.db";
        string _emailOriginal;

        public ModificarContacto(string emailRecibido)
        {
            InitializeComponent();
            _emailOriginal = emailRecibido;
            CargarDatos(emailRecibido);
        }
        private void CargarDatos(string email)
        {
            using (var conn = new SqliteConnection(rutaDB))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT nombre, telefono, email FROM contactos WHERE email=@mail", conn))
                {
                    cmd.Parameters.AddWithValue("@mail", email);
                    using (var lector = cmd.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            TxtNombre.Text = lector.GetString(0);
                            TxtTelefono.Text = lector.GetString(1);
                            LblEmailDisplay.Text = lector.GetString(2);
                        }
                    }
                }
                conn.Close();
            }
        }
        private async void BtnActualizar_Click(object sender, EventArgs e)
        {
            using (var conn = new SqliteConnection(rutaDB))
            {
                conn.Open();
                string sqlUpdate = "UPDATE contactos SET nombre=@nom, telefono=@tlf WHERE email=@mailOriginal";
                using (var cmd = new SqliteCommand(sqlUpdate, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", TxtNombre.Text);
                    cmd.Parameters.AddWithValue("@tlf", TxtTelefono.Text);
                    cmd.Parameters.AddWithValue("@mailOriginal", _emailOriginal);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
            await Navigation.PopAsync();
        }

    }
}
