using ClubCATV_P.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ClubCATV_P.Pages
{
    public partial class Bitacora : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cargar todos los pedidos con el nombre del cliente
                CargarPedidos();
            }
        }

        private void CargarPedidos()
        {
            using (SqlConnection connection = new ConexionDB().ObtenerConexion())
            {
                string query = @"
                    SELECT 
                        p.PedidoID,
                        u.NombreCompleto AS NombreCliente,
                        p.FechaPedido,
                        p.Total
                    FROM Pedidos p
                    INNER JOIN Usuarios u ON p.UsuarioID = u.UsuarioID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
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
                // Obtener el PedidoID directamente desde CommandArgument
                string pedidoId = e.CommandArgument.ToString();

                // Cargar los detalles del pedido
                CargarDetallePedido(pedidoId);
            }
        }

        private void CargarDetallePedido(string pedidoId)
        {
            using (SqlConnection connection = new ConexionDB().ObtenerConexion())
            {
                string query = @"
            SELECT 
                pr.NombreProducto,
                dp.Cantidad,
                dp.Subtotal
            FROM DetallePedido dp
            INNER JOIN Productos pr ON dp.ProductoID = pr.ProductoID
            WHERE dp.PedidoID = @PedidoID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@PedidoID", pedidoId);

                DataTable dtDetalle = new DataTable();
                adapter.Fill(dtDetalle);

                // Vincular los detalles al GridView
                gvDetallePedido.DataSource = dtDetalle;
                gvDetallePedido.DataBind();
            }

            // Mostrar el modal
            ScriptManager.RegisterStartupScript(this, this.GetType(), "MostrarModal", "mostrarModal();", true);
        }


    }
}
