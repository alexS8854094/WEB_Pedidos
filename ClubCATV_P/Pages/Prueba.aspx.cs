using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ClubCATV_P.Pages
{
    public partial class Prueba : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Puedes agregar cualquier código para cargar inicialmente si es necesario
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string searchTerm = txtBuscar.Text.Trim(); // Obtener lo que se busca

            if (!string.IsNullOrEmpty(searchTerm))
            {
                // Ejecutar procedimiento almacenado con el término de búsqueda
                BuscarProductos(searchTerm);
            }
            else
            {
                // Si no hay término de búsqueda, limpiar el GridView
                gvProductos.DataSource = null;
                gvProductos.DataBind();
            }
        }

        private void BuscarProductos(string searchTerm)
        {
            // Reemplaza con tu cadena de conexión

            string connectionString = ConfigurationManager.ConnectionStrings["ClubCATVConnectionString"].ConnectionString;
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_rpt_producto");
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@searchTerm", searchTerm); // Parámetro para el término de búsqueda

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvProductos.DataSource = dt; // Asignar los datos al GridView
                    gvProductos.DataBind();
                }
                catch (Exception ex)
                {
                    // Manejar errores si es necesario
                    Response.Write("Error: " + ex.Message);
                }
            }
        }
    }
}
