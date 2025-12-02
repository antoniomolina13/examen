using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace examen
{
    public partial class Inicio : ContentPage
    {
        string rutaDB = "Data Source=contactos.db";

        public Inicio()
        {
            InitializeComponent();
            PrepararBaseDeDatos();
        }

        private void PrepararBaseDeDatos()
        {
            using (var conn = new SqliteConnection(rutaDB))
            {
                conn.Open();
                string sqlCrear = @"CREATE TABLE IF NOT EXISTS contactos(
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    nombre TEXT NOT NULL,
                                    telefono TEXT,
                                    email TEXT UNIQUE NOT NULL
                                );";

                using (var cmd = new SqliteCommand(sqlCrear, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }

        private void AlCambiarColor(object sender, EventArgs e)
        {
            var colorSeleccionado = SelectorColor.SelectedItem as string;
            if (!string.IsNullOrEmpty(colorSeleccionado))
            {
                PaginaFondo.BackgroundColor = Color.Parse(colorSeleccionado);
            }
        }

    }
}
