using ClubCATV_P.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace ClubCATV_P.Pages
{
    public partial class Historial : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Asumiendo que el UsuarioID se guarda en la sesión
                int usuarioID = (int)Session["UsuarioID"];

                // Cargar los pedidos del cliente
                CargarPedidos(usuarioID);
            }
        }

        private void CargarPedidos(int usuarioID)
        {
            // Usar la clase ConexionDB para obtener la conexión
            using (SqlConnection connection = new ConexionDB().ObtenerConexion())
            {
                string query = "SELECT PedidoId, FechaPedido, Total FROM Pedidos WHERE UsuarioID = @UsuarioID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@UsuarioID", usuarioID);

                DataTable dtPedidos = new DataTable();
                adapter.Fill(dtPedidos);

                gvPedidos.DataSource = dtPedidos;
                gvPedidos.DataBind();
            }
        }

        protected void gvPedidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VerDetalles")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                // Asegúrate de que rowIndex esté dentro del rango
                if (rowIndex >= 0 && rowIndex < gvPedidos.Rows.Count)
                {
                    string pedidoId = gvPedidos.DataKeys[rowIndex].Value.ToString();

                    // Cargar los detalles del pedido usando pedidoId
                    CargarDetallePedido(pedidoId);
                }
                else
                {
                    // Manejo de error si el índice está fuera de rango
                    Console.WriteLine("Índice fuera de rango");
                }
            }
        }

        private void CargarDetallePedido(string pedidoId)
        {
            // Usar la clase ConexionDB para obtener la conexión
            using (SqlConnection connection = new ConexionDB().ObtenerConexion())
            {
                // Actualizar la consulta para unirse a la tabla Productos
                string query = @"
            SELECT p.NombreProducto, dp.Cantidad, dp.Subtotal
            FROM DetallePedido dp
            INNER JOIN Productos p ON dp.ProductoID = p.ProductoID
            WHERE dp.PedidoID = @PedidoID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@PedidoID", pedidoId);

                DataTable dtDetalle = new DataTable();
                adapter.Fill(dtDetalle);

                gvDetallePedido.DataSource = dtDetalle;
                gvDetallePedido.DataBind();

                // Mostrar el GridView de detalles
                gvDetallePedido.Visible = true;
            }
        }

    }
}
