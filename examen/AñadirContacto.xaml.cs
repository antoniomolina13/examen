using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace examen
{
    public partial class AñadirContacto : ContentPage
    {
        string rutaDB = "Data Source=contactos.db";

        public AñadirContacto()
        {
            InitializeComponent();
        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtEmail.Text)) return;

            try
            {
                using (var conn = new SqliteConnection(rutaDB))
                {
                    conn.Open();
                    string sqlInsert = "INSERT INTO contactos (nombre, telefono, email) VALUES (@nom, @tlf, @mail)";

                    using (var cmd = new SqliteCommand(sqlInsert, conn))
                    {
                        cmd.Parameters.AddWithValue("@nom", TxtNombre.Text ?? "");
                        cmd.Parameters.AddWithValue("@tlf", TxtTelefono.Text ?? "");
                        cmd.Parameters.AddWithValue("@mail", TxtEmail.Text);
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlert("Error", "El correo ya existe o hubo un fallo.", "OK");
            }
        }

    }
}
