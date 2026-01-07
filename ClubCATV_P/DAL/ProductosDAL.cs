using ClubCATV_P.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ClubCATV_P.DAL
{
    public class ProductosDAL
    {
        private ConexionDB conexionDB = new ConexionDB();

        public List<Producto> ObtenerProductosDisponibles()
        {
            List<Producto> productos = new List<Producto>();

            using (SqlConnection conexion = conexionDB.ObtenerConexion())
            {
                string query = "SELECT ProductoID, NombreProducto, Precio, Descripcion,CategoriaID FROM Productos WHERE Disponible = 1";
                SqlCommand command = new SqlCommand(query, conexion);
                conexion.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        productos.Add(new Producto
                        {
                            ProductoID = reader.GetInt32(0),
                            NombreProducto = reader.GetString(1),
                            Precio = reader.GetDecimal(2),
                           Descripcion = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            CategoriaID = reader.GetInt32(4)
                        });
                    }
                }
            }

            return productos;
        }
    }
}