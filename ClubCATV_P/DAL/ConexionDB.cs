using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ClubCATV_P.DAL
{
    public class ConexionDB
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["RestauranteDB"].ConnectionString;

        public SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(connectionString);
            conexion.Open();
            return conexion;
        }
        //Método para buscar un producto por ID

        public DataTable EjecutarConsulta(string query, SqlParameter[] parametros = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        // Método para ejecutar consultas sin retorno (UPDATE, DELETE, INSERT)
        public void EjecutarConsultaSinRetorno(string query, SqlParameter[] parametros)
        {
            // Usa el nombre "RestauranteDB" de tu cadena de conexión
            string cadenaConexion = ConfigurationManager.ConnectionStrings["RestauranteDB"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    // Agrega los parámetros al comando
                    if (parametros != null)
                    {
                        comando.Parameters.AddRange(parametros);
                    }

                    // Ejecuta la consulta
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
