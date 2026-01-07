using ClubCATV_P.DAL;
using ClubCATV_P.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ClubCATV_P.Pages.ordenar;


namespace ClubCATV_P.Pages
{
    public partial class Tablas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        
           if (!IsPostBack)
            {
                InicializarSesiones(); // Inicializa las listas en la sesión si no existen.
                CargarTablas(); // Carga las tablas con los datos actualizados.
            }
        
        }
       
      
        private void InicializarSesiones()
        {
            if (Application["CarritoConfirmado"] == null)
            {
                Application["CarritoConfirmado"] = new List<Pedido>
        {
           
        };
            }

            if (Session["CarritoConfir"] == null)
            {
                Session["CarritoConfir"] = new List<Pedido>();
            }

            if (Session["CarritoRealizado"] == null)
            {
                Session["CarritoRealizado"] = new List<Pedido>();
            }
        }

        protected void CargarTablas()
        {
            var carritoSinConfirmar = Application["CarritoConfirmado"] as List<Pedido> ?? new List<Pedido>();
            var carritoConfirmados = Application["CarritoConfir"] as List<Pedido> ?? new List<Pedido>();
            var carritoRealizados = Application["CarritoRealizado"] as List<Pedido> ?? new List<Pedido>();

            // Verifica si hay datos en las listas
            if (carritoSinConfirmar.Count == 0 && carritoConfirmados.Count == 0 && carritoRealizados.Count == 0)
            {
                Console.WriteLine("No hay datos en las listas para mostrar.");
            }

            rptSinConfirmar.DataSource = carritoSinConfirmar;
            rptSinConfirmar.DataBind();

            rptConfirmados.DataSource = carritoConfirmados;
            rptConfirmados.DataBind();

            rptRealizados.DataSource = carritoRealizados;
            rptRealizados.DataBind();
        }




        protected void BtnConfirmar_Command(object sender, CommandEventArgs e)
        {
            var pedidoId = e.CommandArgument.ToString();
            var pedidosSinConfirmar = Application["CarritoConfirmado"] as List<Pedido> ?? new List<Pedido>();
            var pedidosConfirmados = Session["CarritoConfir"] as List<Pedido> ?? new List<Pedido>();

            var pedido = pedidosSinConfirmar.FirstOrDefault(p => p.PedidoId == pedidoId);
            if (pedido != null)
            {
                pedidosSinConfirmar.Remove(pedido);
                pedidosConfirmados.Add(pedido);

                // Guardar el pedido en la base de datos
                GuardarPedidoEnBaseDeDatos(pedido);

                Application["CarritoConfirmado"] = pedidosSinConfirmar;
                Application["CarritoConfir"] = pedidosConfirmados;

                // Generar token único
                string token = Guid.NewGuid().ToString();

                // Guardar el token en la sesión
                Application["TokenActual"] = token;

                // Generar la URL (sin incluir el token en la URL)
                string url = $"ordenar.aspx?pedidoId={pedidoId}";

                // Redirigir a la página existente
                //ScriptManager.RegisterStartupScript(this, GetType(), "RedirigirOrdenar", $"window.open('{url}', '_blank');", true);

                // Recargar las tablas
                CargarTablas();
                Response.Redirect(Request.RawUrl);
            }
        }
        private void GuardarPedidoEnBaseDeDatos(Pedido pedido)
        {
            // Define tu cadena de conexión
            using (SqlConnection connection = new ConexionDB().ObtenerConexion())
            {
                // Verifica que la conexión esté abierta
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                // Define la consulta SQL para insertar el pedido en la tabla Pedidos
                string query = "INSERT INTO Pedidos (UsuarioID, FechaPedido, Total, Estado) " +
                               "VALUES (@UsuarioID, @FechaPedido, @Total, @Estado); " +
                               "SELECT SCOPE_IDENTITY();";  // Obtiene el ID del pedido recién insertado

                SqlCommand command = new SqlCommand(query, connection);

                // Asigna los parámetros
                command.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = pedido.UsuarioID;
                command.Parameters.Add("@FechaPedido", SqlDbType.DateTime).Value = pedido.FechaPedido ?? (object)DBNull.Value;
                command.Parameters.Add("@Total", SqlDbType.Decimal).Value = pedido.Total.HasValue ? (object)pedido.Total.Value : DBNull.Value;
                command.Parameters.Add("@Estado", SqlDbType.NVarChar, 50).Value = pedido.Estado ?? (object)DBNull.Value;

                // Ejecutar el comando e insertar el pedido
                try
                {
                    // Ejecutar el comando para insertar el pedido y obtener el PedidoID
                    int pedidoId = Convert.ToInt32(command.ExecuteScalar());

                    // Ahora insertamos los detalles en la tabla DetallePedido
                    foreach (var item in pedido.Productos)
                    {
                        string detalleQuery = "INSERT INTO DetallePedido (PedidoID, ProductoID, Cantidad, Subtotal) " +
                                              "VALUES (@PedidoID, @ProductoID, @Cantidad, @Subtotal)";

                        SqlCommand detalleCommand = new SqlCommand(detalleQuery, connection);
                        detalleCommand.Parameters.Add("@PedidoID", SqlDbType.Int).Value = pedidoId;
                        detalleCommand.Parameters.Add("@ProductoID", SqlDbType.Int).Value = item.ProductoID;  // Asumiendo que CarritoItem tiene ProductoID
                        detalleCommand.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;
                        detalleCommand.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = item.Subtotal;

                        // Ejecutar el comando para insertar los detalles del pedido
                        detalleCommand.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    // Manejo de excepciones para capturar el error y ver detalles
                    Console.WriteLine("Error SQL: " + ex.Message);
                    throw;
                }
            }
        }


        protected void BtnRealizar_Command(object sender, CommandEventArgs e)
        {
            var pedidoId = e.CommandArgument.ToString();
            var pedidosConfirmados = Application["CarritoConfir"] as List<Pedido> ?? new List<Pedido>();
            var pedidosRealizados = Application["CarritoRealizado"] as List<Pedido> ?? new List<Pedido>();

            var pedido = pedidosConfirmados.FirstOrDefault(p => p.PedidoId == pedidoId);
            if (pedido != null)
            {
                pedidosConfirmados.Remove(pedido);
                pedidosRealizados.Add(pedido);

                Application["CarritoConfir"] = pedidosConfirmados;
                Application["CarritoRealizado"] = pedidosRealizados;

                CargarTablas();
                Response.Redirect(Request.RawUrl);
            }
            
        }

        protected void BtnEliminar_Command(object sender, CommandEventArgs e)
        {
            // Obtén el ID del pedido desde el CommandArgument
            var pedidoId = e.CommandArgument.ToString();

            // Obtén las listas de pedidos de la sesión
            var pedidosRealizados = Application["CarritoRealizado"] as List<Pedido> ?? new List<Pedido>();

            // Busca el pedido en la lista
            var pedidoAEliminar = pedidosRealizados.FirstOrDefault(p => p.PedidoId == pedidoId);

            if (pedidoAEliminar != null)
            {
                // Eliminar el pedido de la lista
                pedidosRealizados.Remove(pedidoAEliminar);

                // Actualizar la sesión con la lista modificada
                Application["CarritoRealizado"] = pedidosRealizados;

                // Recargar las tablas para reflejar los cambios
                CargarTablas();

                // Opcional: Puedes agregar un mensaje de confirmación para el usuario
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Pedido eliminado correctamente.');", true);
            }
            else
            {
                // Si no se encuentra el pedido
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No se encontró el pedido para eliminar.');", true);
            }
        }

        // Método que obtiene el PedidoId real desde la base de datos usando el token temporal
        public string ObtenerPedidoIdReal(string tokenTemporal)
        {
            // Aquí deberías realizar la consulta a la base de datos para obtener el PedidoId real
            string idReal = ""; // Valor obtenido de la base de datos

            // Lógica para obtener el PedidoId real desde la base de datos
            // Ejemplo: SELECT PedidoId FROM Pedidos WHERE Token = @tokenTemporal

            return idReal;
        }

        protected void btnMenuNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Menú
            Response.Redirect("~/Pages/Menu.aspx"); // Redirige a la página del Menú
        }

        // Método para manejar el evento del botón Ordenar
        protected void btnOrdenarNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Ordenar
            Response.Redirect("~/Pages/Ordenar.aspx"); // Redirige a la página de Ordenar
        }
        protected void btnBuscarNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Buscar
            Response.Redirect("buscar_productos.aspx");
        }
    }
}
