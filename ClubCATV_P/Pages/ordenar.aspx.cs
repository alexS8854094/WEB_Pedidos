using ClubCATV_P.DAL;
using ClubCATV_P.Models;
using System.Web.Script.Serialization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ClubCATV_P.Pages.Tablas;
using System.Data.SqlClient;

namespace ClubCATV_P.Pages
{
    public partial class ordenar : System.Web.UI.Page
    {
        // Estructura para el producto en el carrito
        public class CarritoItem
        {
            public string PedidoId { get; set; } // Identificador único del pedido
            public int ProductoID { get; set; }
            public string NombreProducto { get; set; }
            public decimal Precio { get; set; }
            public int Cantidad { get; set; }
            public int CategoriaID { get; set; }
            public decimal Subtotal
            {
                get
                {
                    return Precio * Cantidad;
                }
            }
        }
        public class Pedido
        {
            public int UsuarioID { get; set; }
            public string PedidoId { get; set; } // Identificador único del pedido
            public DateTime? FechaPedido { get; set; }  // Fecha del pedido
            public List<CarritoItem> Productos { get; set; } // Lista de productos
            public string NombreCliente { get; set; } // Nombre completo del cliente
            public decimal? Total  { get; set; }
            public string Estado { get; set; }
            public int ProductoID { get; set; } // Agrega esta línea para incluir ProductoID
       
        }


        protected void Page_Load(object sender, EventArgs e)
        {
        

            if (!IsPostBack)
    {
        MostrarEstadoPedido();
    }

            if (!IsPostBack)
            {
                MostrarCarrito();  // Llamamos a la función MostrarCarrito solo una vez durante la carga inicial de la página
            }
            if (!IsPostBack)
            {
                CargarCarrito();
            }

            if (!IsPostBack)
            {
                if (Application["NombreCompleto"] != null)
                {
                    lblUsuario.Text =  Application["NombreCompleto"].ToString();
                }
                else
                {
                    lblUsuario.Text = "Bienvenido, Invitado";
                }
            }
            if (!IsPostBack && Application["NombreCompleto"] != null)
            {
                string nombreCompleto = Application["NombreCompleto"].ToString();
                ClientScript.RegisterStartupScript(this.GetType(), "mostrarModal", $"mostrarModal('{nombreCompleto}');", true);
            }

            if (Application["ProductosSeleccionados"] != null)
            {
                List<string> productos = Application["ProductosSeleccionados"] as List<string>;

                foreach (var producto in productos)
                {
                    string[] datos = producto.Split(',');
                    if (datos.Length > 4) { }
                    int productoID = int.Parse(datos[0]);
                    string nombre = datos[1];
                    decimal precio = decimal.Parse(datos[2]);
                    int nombrecategoria = int.Parse(datos[3]);

                    // Crea un botón dinámicamente
                    Button btnProducto = new Button
                    {
                        ID = $"btnProducto_{productoID}",
                        Text = $"{nombre} - {precio.ToString("C2", new CultureInfo("es-HN"))}",
                        CssClass = "producto-boton", // Clase CSS para estilizar
                        CommandArgument = $"{productoID},{nombre},{precio}"
                    };

                    btnProducto.Click += BtnProducto_Click; // Asocia el evento Click
                    Literal saltoLinea = new Literal { Text = "<br/>" };

                    // Agrega el botón al PlaceHolder correspondiente
                    switch (nombrecategoria)
                    {
                        case 1: // Carnes
                            phCarnes.Controls.Add(btnProducto);
                            phCarnes.Controls.Add(saltoLinea);
                            break;
                        case 2: // Complementos
                            phComplementos.Controls.Add(btnProducto);
                            phComplementos.Controls.Add(saltoLinea);
                            break;
                        case 3: // Snacks
                            phSnacks.Controls.Add(btnProducto);
                            phSnacks.Controls.Add(saltoLinea);
                            break;
                        case 4: // Sopas
                            phSopas.Controls.Add(btnProducto);
                            phSopas.Controls.Add(saltoLinea);
                            break;
                        default:
                            // Si el CategoriaID no coincide con ningún valor
                            break;
                    }
                }
            }


        }



        private void CargarCarrito()
        {
            if (Application["Carrito"] != null)
            {
                var carrito = (List<CarritoItem>)Application["Carrito"];
                rptCarrito.DataSource = carrito;
                rptCarrito.DataBind();
            }
        }
        protected void BtnProducto_Click(object sender, EventArgs e)
        {
            Button btnProducto = (Button)sender;
            string[] datos = btnProducto.CommandArgument.Split(',');

            // Validar la longitud de datos y asignar valores por defecto
            int productoID = datos.Length > 0 ? int.Parse(datos[0]) : 0; // Asigna 0 si no hay valor
            string nombre = datos.Length > 1 ? datos[1] : "Producto desconocido"; // Asigna un nombre por defecto
            decimal precio = datos.Length > 2 ? decimal.Parse(datos[2]) : 0.00m; // Precio por defecto 0.00
            int categoriaID = datos.Length > 3 ? int.Parse(datos[3]) : -1; // Categoría desconocida (usa -1)

            List<CarritoItem> carrito = Application["Carrito"] as List<CarritoItem> ?? new List<CarritoItem>();

            // Consultar cantidad disponible (usar productoID por defecto si no se especifica)
            int cantidadDisponible = ObtenerCantidadDisponible(productoID);
            int totalEnCarrito = carrito.Where(item => item.ProductoID == productoID).Sum(item => item.Cantidad);

            if (totalEnCarrito >= cantidadDisponible)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('No hay más unidades disponibles de {nombre}.');", true);
                return;
            }


            CarritoItem itemExistente = carrito.FirstOrDefault(item => item.ProductoID == productoID);

            if (itemExistente != null)
            {
                itemExistente.Cantidad++;
            }
            else
            {
                carrito.Add(new CarritoItem
                {
                    ProductoID = productoID,
                    NombreProducto = nombre,
                    Precio = precio,
                    Cantidad = 1,
                    CategoriaID = categoriaID
                });
            }
   
            Application["Carrito"] = carrito;

            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Producto {nombre} agregado al carrito!');", true);

            // Opcional: recargar la página para reflejar los cambios
            Response.Redirect(Request.RawUrl);

        }



        // Método simulado para obtener la cantidad disponible (puedes ajustarlo a tu base de datos)
        private int ObtenerCantidadDisponible(int productoID)
        {
            int cantidadDisponible = 0;
            ConexionDB conexionDB = new ConexionDB();
            // Consulta SQL para obtener la cantidad disponible
            string query = "SELECT CantidadDisponible FROM Productos WHERE ProductoID = @ProductoID"; 
            
            using (SqlConnection connection = conexionDB.ObtenerConexion())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductoID", productoID);

                    try
                    {
                        
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int cantidad))
                        {
                            cantidadDisponible = cantidad;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Manejo de errores
                        ClientScript.RegisterStartupScript(this.GetType(), "error", $"alert('Error al consultar la cantidad disponible: {ex.Message}');", true);
                    }
                }
            }

            return cantidadDisponible;
        }



  
        protected void MostrarCarrito()
        {
            if (Application["Carrito"] != null)
            {
                // Recupera el carrito como List<CarritoItem>
                List<CarritoItem> carrito = Application["Carrito"] as List<CarritoItem>;

                // phCarrito.Controls.Clear(); // Limpia el contenido previo

               
            }
        }



        

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (Application["Carrito"] != null)
            {
                // Obtenemos el carrito actual
                List<CarritoItem> carrito = Application["Carrito"] as List<CarritoItem>;

                if (carrito != null && carrito.Count > 0)
                {
                    // Obtener información del cliente y pedido
                    string nombreCompleto = Session["NombreCompleto"] != null ? Session["NombreCompleto"].ToString() : "Invitado";
                    int usuarioID = Session["UsuarioID"] != null ? (int)Session["UsuarioID"] : 0;
                    int productoID = Application["ProductoID"] != null ? (int)Application["ProductoID"] : 0;

                    // Crear el nuevo pedido
                    Pedido nuevoPedido = new Pedido
                    {
                        PedidoId = Guid.NewGuid().ToString(),
                        FechaPedido = DateTime.Now,
                        Productos = carrito,
                        NombreCliente = nombreCompleto,
                        UsuarioID = usuarioID,
                        ProductoID = productoID,
                        Total = carrito.Sum(item => item.Subtotal)
                    };

                    // Guardar el pedido en "CarritoConfirmado"
                    List<Pedido> pedidosConfirmados = Application["CarritoConfirmado"] as List<Pedido> ?? new List<Pedido>();
                    pedidosConfirmados.Add(nuevoPedido);
                    Application["CarritoConfirmado"] = pedidosConfirmados;

                    // Actualizar la cantidad disponible en la base de datos
                    foreach (var item in carrito)
                    {
                        int cantidadDisponible = ObtenerCantidadDisponible(item.ProductoID);

                        if (cantidadDisponible >= item.Cantidad)
                        {
                            // Restar la cantidad comprada del stock disponible
                            ActualizarCantidadEnBaseDeDatos(item.ProductoID, item.Cantidad);
                        }
                        else
                        {
                            // Mensaje si no hay suficiente stock (esto no debería ocurrir en esta etapa)
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('El producto {item.NombreProducto} no tiene suficiente stock.');", true);
                            return;
                        }
                    }

                    // Vaciar el carrito actual
                    Application["Carrito"] = null;

                    // Mostrar un mensaje al usuario confirmando el pedido
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('¡Pedido confirmado y stock actualizado correctamente!');", true);
                }
                else
                {
                    // Mensaje si el carrito está vacío
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('El carrito está vacío.');", true);
                }
            }
            else
            {
                // Mensaje si no existe el carrito en la aplicación
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No hay productos en el carrito para confirmar.');", true);
            }
        }


        // Evento Click del botón Confirmar Carrito
        protected void ConfirmarCarrito_Click(object sender, EventArgs e)
        {
            List<ordenar.CarritoItem> carrito = Session["Carrito"] as List<ordenar.CarritoItem>;

            if (carrito != null && carrito.Count > 0)
            {
                Session["CarritoConfirmado"] = carrito;
                Debug.WriteLine($"Carrito confirmado con {carrito.Count} elementos."); // Depuración
                Response.Redirect("~/Pages/Tablas.aspx");
                 // Redirige a Tablas.aspx
            }
            else
            {
                Debug.WriteLine("El carrito está vacío.");
                Response.Write("<script>alert('El carrito está vacío.');</script>");
            }
            Response.Redirect(Request.RawUrl);
        }



        protected void btnMenuNav_Click(object sender, EventArgs e)
        {
            // Redirige a la página del menú
            Response.Redirect("Menu.aspx");
        }

        protected void btnOrdenarNav_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("Ordenar.aspx");
        }

        protected void btnMenu_Click(object sender, EventArgs e)
        {
            // Redirige a la página del menú
            Response.Redirect("Menu.aspx");
        }

        protected void btnOrdenar_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("Ordenar.aspx");
        }


        private void MostrarEstadoPedido()
        {
            // Recuperar valores desde la sesión o query string
            string pedidoId = Request.QueryString["pedidoId"];
            string token = Application["TokenActual"] as string;

            if (string.IsNullOrEmpty(token))
            {
                // Token no recibido
                lblEstadoPedido.Text = "● No se ha recibido el token.";
                lblEstadoPedido.ForeColor = System.Drawing.Color.Red; // Texto en rojo
                lblEstadoPedido.ToolTip = "Esperando confirmación del pedido.";
            }
            else if (!string.IsNullOrEmpty(token))
            {
                // Token y pedido confirmados
                lblEstadoPedido.Text = "● Pedido aceptado.";
                lblEstadoPedido.ForeColor = System.Drawing.Color.Green; // Texto en verde
                lblEstadoPedido.ToolTip = $"Token recibido: {token}, Pedido ID: {pedidoId}";
            }
            else
            {
                // Estado desconocido (por seguridad)
                lblEstadoPedido.Text = "● Estado desconocido.";
                lblEstadoPedido.ForeColor = System.Drawing.Color.Orange;
                lblEstadoPedido.ToolTip = "Verifique el estado del pedido.";
            }
        }


        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            Button btnEliminar = (Button)sender;
            string nombreProducto = btnEliminar.CommandArgument;  // El nombre del producto a eliminar

            List<CarritoItem> carrito = (List<CarritoItem>)Application["Carrito"];
            if (carrito != null)
            {
                var itemAEliminar = carrito.FirstOrDefault(i => i.NombreProducto == nombreProducto);
                if (itemAEliminar != null)
                {
                    carrito.Remove(itemAEliminar);
                    Application["Carrito"] = carrito;  // Actualiza el carrito en la sesión
                    CargarCarrito();  // Recarga el carrito en la página
                }
            }
        }

        protected void btnHistorialNav_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("Historial.aspx");
        }
        protected void btnInicioNav_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("Inicio.aspx");
        }

        private void ActualizarCantidadEnBaseDeDatos(int productoID, int cantidadReducir)
        {
            ConexionDB conexionDB = new ConexionDB();
            string query = "UPDATE Productos SET CantidadDisponible = CantidadDisponible - @CantidadReducir WHERE ProductoID = @ProductoID AND CantidadDisponible >= @CantidadReducir";

            using (SqlConnection connection = conexionDB.ObtenerConexion())
            {
                // Iniciar transacción
                
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ProductoID", productoID);
                        command.Parameters.AddWithValue("@CantidadReducir", cantidadReducir);

                        int filasAfectadas = command.ExecuteNonQuery();
                        Console.WriteLine($"Filas afectadas: {filasAfectadas}");

                        if (filasAfectadas == 0)
                        {
                            // Si no se actualizó ninguna fila
                            Console.WriteLine("No se pudo actualizar la cantidad. Stock insuficiente o ProductoID incorrecto.");
                            transaction.Rollback();
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('No hay suficiente stock del producto {productoID}.');", true);
                            return;
                        }

                        transaction.Commit();
                        Console.WriteLine("Transacción completada con éxito.");
                    }
                }
                catch (Exception ex)
                {
                    // Manejo de errores
                    Console.WriteLine($"Error: {ex.Message}");
                    transaction.Rollback();
                    ClientScript.RegisterStartupScript(this.GetType(), "error", $"alert('Error al actualizar la cantidad en la base de datos: {ex.Message}');", true);
                }
               
            }
        }





    }
}