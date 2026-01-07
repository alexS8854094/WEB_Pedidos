using ClubCATV_P.DAL;
using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;

namespace ClubCATV_P.Pages
{
    public partial class AgregarComida : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCategorias();
            }
        }

        private void CargarCategorias()
        {
            ConexionDB conexionDB = new ConexionDB();  // Instanciamos la clase ConexionDB

            using (SqlConnection connection = conexionDB.ObtenerConexion())
            {
                try
                {
                    string query = "SELECT CategoriaID, NombreCategoria FROM Categorias";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataReader reader = command.ExecuteReader();
                        ddlCategoria.DataSource = reader;
                        ddlCategoria.DataTextField = "NombreCategoria";
                        ddlCategoria.DataValueField = "CategoriaID";
                        ddlCategoria.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    Response.Write($"<script>alert('Error al cargar categorías: {ex.Message}');</script>");
                }
            }
        }

        // Método del evento 'Click' del botón 'btnGuardar'
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombreProducto = txtNombre.Text;
            decimal precio;
            if (!decimal.TryParse(txtPrecio.Text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands, new CultureInfo("es-HN"), out precio))
            {
                Response.Write("<script>alert('El precio ingresado no es válido.');</script>");
                return;
            }
            int categoriaID = int.Parse(ddlCategoria.SelectedValue);

            ConexionDB conexionDB = new ConexionDB();  // Instanciamos la clase ConexionDB

            using (SqlConnection connection = conexionDB.ObtenerConexion())
            {
                try
                {
                    string query = "INSERT INTO Productos (NombreProducto, CategoriaID, Precio) VALUES (@NombreProducto, @CategoriaID, @Precio)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NombreProducto", nombreProducto);
                        command.Parameters.AddWithValue("@CategoriaID", categoriaID);
                        command.Parameters.AddWithValue("@Precio", precio);

                        int filasAfectadas = command.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            Response.Write("<script>alert('Producto agregado exitosamente');</script>");
                        }
                        else
                        {
                            Response.Write("<script>alert('Hubo un error al agregar el producto');</script>");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Response.Write($"<script>alert('Error al agregar producto: {ex.Message}');</script>");
                }
            }
        }
    }
}
