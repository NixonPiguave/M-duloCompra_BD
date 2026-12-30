using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace ModuloDeCompra_BD.Clases
{
    public class CsConeccionServer
    {
        static SqlConnection con = new SqlConnection();
        static string usuario = "sa";
        static string password = "1234";
        private const string NombreConexion =
            "ModuloDeCompra_BD.Properties.Settings.ModuloComprasConnectionString";

        private static string LeerCadenaConexion()
        {
            var entrada =
                ConfigurationManager.ConnectionStrings[NombreConexion];

            if (entrada == null
                || string.IsNullOrWhiteSpace(entrada.ConnectionString))
            {
                throw new InvalidOperationException(
                    "No se encontró la configuración de conexión.");
            }

            return entrada.ConnectionString;
        }

        private static string cadenaConexion = LeerCadenaConexion();
        public static string Usuario { get => usuario; set => usuario = value; }
        public static string Password { get => password; set => password = value; }
        public static void ActualizarCadenaConexion(string usuario, string password)
        {
            SqlConnectionStringBuilder datos =
                new SqlConnectionStringBuilder(
            LeerCadenaConexion());

            datos.IntegratedSecurity = false;
            datos.UserID = usuario;
            datos.Password = password;

            cadenaConexion = datos.ConnectionString;
        }

        public static SqlConnection CrearConexion()
        {
            return new SqlConnection(cadenaConexion);
        }

        public static SqlConnection ObtenerConexion()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.ConnectionString = cadenaConexion;
                con.Open();

            }
            catch (SqlException e)
            {
                MessageBox.Show("Error al conectar: " + e.Message);
            }
            return con;
        }
        public static bool desconectarse()
        {
            try
            {
                con.Close();

            }
            catch (Exception e)
            {
                MessageBox.Show("Mal" + e.Message);
                return false;
            }
            return true;
        }
    }
}