using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics.Contracts;

namespace ModuloDeCompra_BD.Clases
{
    public class CsComandosSql
    {
        private static SqlConnection conex;
        private static SqlCommand comando;
        string usuario;
        string contraseña;
        public string Usuario { get => usuario; set => usuario = value; }
        public string Contraseña { get => contraseña; set => contraseña = value; }

        public static void Conectar()
        {
            conex = CsConeccionServer.ObtenerConexion();
        }
        private static void ConfigurarComando(string query)
        {
            try
            {
                comando = new SqlCommand(query, conex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la Consulta Sql");
            }
        }
        public static void Desconectar()
        {
            CsConeccionServer.desconectarse();
            comando.Dispose();
        }
        public static DataTable RetornaDatos(string sentencia)
        {
            DataTable dt = new DataTable();
            try
            {
                Conectar();
                ConfigurarComando(sentencia);
                SqlDataAdapter sDA = new SqlDataAdapter(comando);
                sDA.Fill(dt);
                Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.Message);
            }
            return dt;
        }
        public static DataTable RetornaDatosConParametro(string query, SqlParameter parametro)
        {
            using (SqlConnection conexion =
                   CsConeccionServer.CrearConexion())
            using (SqlCommand comandoLocal =
                new SqlCommand(query, conexion))
            using (SqlDataAdapter adaptador =
                new SqlDataAdapter(comandoLocal))
            {
                comandoLocal.Parameters.Add(parametro);

                DataTable tabla = new DataTable();

                conexion.Open();
                adaptador.Fill(tabla);

                return tabla;
            }
        }
        public static bool InserDeletUpdate(string coman)
        {
            int result = 0;
            try
            {
                Conectar();
                ConfigurarComando(coman);
                result = comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error " + ex.Message);
            }
            return result > 0;
        }
        public static bool verificar(string comand)
        {
            using (SqlConnection conexion =
                CsConeccionServer.CrearConexion())
            using (SqlCommand comandoLocal =
                new SqlCommand(comand, conexion))
            {
                conexion.Open();

                using (SqlDataReader lector =
                    comandoLocal.ExecuteReader())
                {
                    return lector.Read();
                }
            }
        }
        public static string verificarlogin(string user, string Contraseña)
        {
            string rol = string.Empty;
            Conectar();

            string query = $"select R.Rol from [MC-Usuario] U inner join [MC-Roles] R on U.ID_Rol=R.ID_Rol where   U.Usuario= '{user}' and U.Contraseña ='{Contraseña}'";
            ConfigurarComando(query);
            SqlDataReader reader = comando.ExecuteReader();
            if (reader.Read())
            {
                rol = reader["Rol"].ToString();
            }
            Desconectar();
            return rol;
        }
        public static bool verificarRol(string usuario)
        {
            bool permiso = false;
            Conectar();
            string query = $"select U.Usuario, R.Rol from [MC-Usuario] as U inner join [MC-Roles] as R on U.ID_Rol = R.ID_Rol where U.Usuario = '{usuario}' and (R.Rol = 'Administrador' or R.Rol = 'Jefe Departamentario')";
            SqlDataReader reader = comando.ExecuteReader();
            if (reader.Read())
            {
                permiso = true;
            }
            Desconectar();
            return permiso;
        }
        public static int ObtenerIdUsuario(string user, string Contraseña)
        {
            
            int id=-1;
            Conectar();

            string query = $"select U.ID_Usuario from [MC-Usuario] U inner join [MC-Roles] R on U.ID_Rol=R.ID_Rol where   U.Usuario= '{user}' and U.Contraseña ='{Contraseña}'";
            ConfigurarComando(query);
            SqlDataReader reader = comando.ExecuteReader();
            if (reader.Read())
            {
                id = Convert.ToInt32(reader["ID_Usuario"].ToString());
            }
            Desconectar();
            return id;
        }
        
        public static string GenerarSecuencial(string secuencia)
        {
            string secu = secuencia;
            int sufijo = 0;

            while (verificar($"select * from [Orden de Compra] where NumOrden='{secu}'"))
            {
                sufijo++;
                secu = secuencia.Substring(0, secuencia.Length - sufijo.ToString().Length) + sufijo.ToString();
            }
            return secu;
        }
        public static int[] Funcion_Rol(string user, string contraseña)
        {
            Conectar();

            string countQuery = $"SELECT COUNT(RF.ID_Funcion) FROM [MC-Usuario] U INNER JOIN [MC-Roles] R ON U.ID_Rol = R.ID_Rol INNER JOIN [MC-Roles_Funciones] RF ON R.ID_Rol = RF.ID_Rol WHERE U.Usuario = '{user}' AND U.Contraseña = '{contraseña}'";

            ConfigurarComando(countQuery);

            int count = Convert.ToInt32(comando.ExecuteScalar());

            int[] funciones = new int[count];

            if (count > 0)
            {
                string Query = $"SELECT RF.ID_Funcion FROM [MC-Usuario] U INNER JOIN [MC-Roles] R ON U.ID_Rol = R.ID_Rol INNER JOIN [MC-Roles_Funciones] RF ON R.ID_Rol = RF.ID_Rol WHERE U.Usuario = '{user}' AND U.Contraseña = '{contraseña}'";

                ConfigurarComando(Query);

                SqlDataReader reader = comando.ExecuteReader();
                int x = 0;

                while (reader.Read())
                {
                    funciones[x] = Convert.ToInt32(reader["ID_Funcion"]);
                    x++;
                }
            }
            Desconectar();
            return funciones;
        }
        public static int obtenerID(string sentencia)
        {
            Conectar();
            string query = sentencia;
            ConfigurarComando(query);
            object result = comando.ExecuteScalar();
            Desconectar();

            if (result == null || result == DBNull.Value)
            {
                throw new Exception("La consulta no devolvió ningún resultado.");
            }

            try
            {
                return Convert.ToInt32(result);
            }
            catch (FormatException)
            {
                throw new Exception($"No se pudo convertir el valor '{result}' a número. Verifica que la consulta devuelva un ID válido.");
            }
        }
        public static int Tam(string sentencia)
        {
            using (SqlConnection conexion =
                CsConeccionServer.CrearConexion())
            using (SqlCommand comandoLocal =
                new SqlCommand(sentencia, conexion))
            {
                conexion.Open();

                return Convert.ToInt32(
                    comandoLocal.ExecuteScalar());
            }

        }
        public static int[] IDmod(int idrol)
        {
            Conectar();

            string countQuery = $"select count(*) from [MC-Roles_Funciones] where ID_Rol='{idrol}'";

            ConfigurarComando(countQuery);

            int count = Convert.ToInt32(comando.ExecuteScalar());

            int[] funciones = new int[count];

            if (count > 0)
            {
                string Query = $"SELECT ID_Funcion FROM [MC-Roles_Funciones]  WHERE ID_Rol='{idrol}'";

                ConfigurarComando(Query);

                SqlDataReader reader = comando.ExecuteReader();
                int x = 0;

                while (reader.Read())
                {
                    funciones[x] = Convert.ToInt32(reader["ID_Funcion"]);
                    x++;
                }
            }
            Desconectar();
            return funciones;

        }

        public static int EjecutarAfectados(
        string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion =
                CsConeccionServer.CrearConexion())
            using (SqlCommand comandoLocal =
                new SqlCommand(sql, conexion))
            {
                comandoLocal.Parameters.AddRange(parametros);

                conexion.Open();

                return comandoLocal.ExecuteNonQuery();
            }
        }
    }
}
