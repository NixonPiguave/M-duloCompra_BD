using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModuloDeCompra_BD.Clases
{
    public class CsUsuario
    {
        int Id;
        string nombre;
        string apellido;
        string usuario;
        string cedula;
        string contraseña;
        string contraseña2;
        int departamento;
        int rol;
        string rolname;
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Usuario { get => usuario; set => usuario = value; }
        public string Cedula { get => cedula; set => cedula = value; }
        public string Contraseña { get => contraseña; set => contraseña = value; }
        public string Contraseña2 { get => contraseña2; set => contraseña2 = value; }
        public int Departamento { get => departamento; set => departamento = value; }
        public int Rol { get => rol; set => rol = value; }
        public int ID { get => Id; set => Id = value; }
        public string Rolname { get => rolname; set => rolname = value; }

        public bool AñadirUser()
        {
            const string sql = @"
            INSERT INTO [MC-Usuario]
                (Nombre, Apellido, Cedula, Contraseña,
                ID_Depa, ID_Rol, Usuario, ClaveDB)
            VALUES
                (@nombre, @apellido, @cedula, @clave,
                @depa, @rol, @usuario, @claveDb)";

            try
            {
                int filas = CsComandosSql.EjecutarAfectados(
                    sql,
                    new SqlParameter("@nombre", SqlDbType.NVarChar, -1)
                    {
                        Value = nombre
                    },
                    new SqlParameter("@apellido", SqlDbType.NVarChar, -1)
                    {
                        Value = apellido
                    },
                    new SqlParameter("@cedula", SqlDbType.NVarChar, -1)
                    {
                        Value = cedula
                    },
                    new SqlParameter("@clave", SqlDbType.NVarChar, -1)
                    {
                        Value = contraseña
                    },
                    new SqlParameter("@depa", SqlDbType.Int)
                    {
                        Value = departamento
                    },
                    new SqlParameter("@rol", SqlDbType.Int)
                    {
                        Value = rol
                    },
                    new SqlParameter("@usuario", SqlDbType.NVarChar, -1)
                    {
                        Value = usuario
                    },
                    new SqlParameter("@claveDb", SqlDbType.NVarChar, -1)
                    {
                        Value = contraseña2
                    });

                if (filas <= 0)
                {
                    MessageBox.Show(
                        "No se pudo confirmar el registro. "
                        + "Revise antes de reintentar.");
                    return false;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al registrar el usuario: " + ex.Message);
                return false;
            }

            string query2 = $"CREATE LOGIN [{usuario}] WITH PASSWORD = '{contraseña2}';" +
                $"USE ModuloCompras; " +
                $"CREATE USER [{usuario}] FOR LOGIN [{usuario}]" +
                $"EXEC sp_addrolemember 'db_owner', '{usuario}'" +
                $"ALTER SERVER ROLE securityadmin ADD MEMBER [{usuario}];"; ;
            CsComandosSql.InserDeletUpdate(query2);

            return true;
        }
        public bool ModificarUser()
        {
            const string sql = @"
            UPDATE [MC-Usuario] SET Nombre = @nombre, Apellido = @apellido, Cedula = @cedula, Usuario = @usuario, Contraseña = @clave
            WHERE ID_Usuario = @id";

            try
            {
                int filas = CsComandosSql.EjecutarAfectados(
                    sql,
                    new SqlParameter("@nombre", SqlDbType.NVarChar, -1)
                    {
                        Value = nombre
                    },
                    new SqlParameter("@apellido", SqlDbType.NVarChar, -1)
                    {
                        Value = apellido
                    },
                    new SqlParameter("@cedula", SqlDbType.NVarChar, -1)
                    {
                        Value = cedula
                    },
                    new SqlParameter("@usuario", SqlDbType.NVarChar, -1)
                    {
                        Value = usuario
                    },
                    new SqlParameter("@clave", SqlDbType.NVarChar, -1)
                    {
                        Value = contraseña
                    },
                    new SqlParameter("@id", SqlDbType.Int)
                    {
                        Value = Id
                    });

                return filas > 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al modificar el usuario: "
                    + ex.Message);
                return false;
            }
        }
        public bool EliminarUser()
        {
            const string sql = @"
            DELETE FROM [MC-Usuario]
            WHERE ID_Usuario = @id";

            try
            {
                return CsComandosSql.EjecutarAfectados(
                    sql,
                    new SqlParameter("@id", SqlDbType.Int)
                    {
                        Value = Id
                    }) > 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al eliminar el usuario: "
                    + ex.Message);
                return false;
            }
        }

        public DataTable ListadoUser()
        {
            string query = "select U.ID_Usuario, U.Nombre, U.Apellido, U.Cedula, U.Usuario, U.Contraseña,R.ID_Rol, R.Rol, D.ID_Depa," +
                " D.Nombre_Departamento from [MC-Departamento] D inner join [MC-Usuario] U on D.ID_Depa= U.ID_Depa \r\ninner join [MC-Roles] R on U.ID_Rol= R.ID_Rol";
            return CsComandosSql.RetornaDatos(query);
        }
    }
}
