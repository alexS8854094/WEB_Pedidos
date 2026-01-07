using ClubCATV_P.DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using static ClubCATV_P.Pages.ordenar;
using System.Globalization;

namespace ClubCATV_P.Pages
{
    public partial class buscar_productos : System.Web.UI.Page
    {
        private ConexionDB conexion;

        protected void Page_Load(object sender, EventArgs e)
        {
            conexion = new ConexionDB();
        }

        public void BuscarProductos(string buscar)
        {
            string query;

            // Si el usuario busca por un número, asume que es un ID
            if (int.TryParse(buscar, out int idBusqueda))
            {
                query = @"SELECT p.ProductoID, p.NombreProducto, c.CategoriaID, c.NombreCategoria, p.Precio, p.Descripcion, p.CantidadDisponible
                              FROM Productos p
                            JOIN Categorias c ON p.CategoriaID = c.CategoriaID
                    WHERE p.ProductoID = @BuscarID OR c.CategoriaID = @BuscarID";
            }
            else
            {
                // Búsqueda por texto (NombreProducto o NombreCategoria)
                query = @"SELECT p.ProductoID, p.NombreProducto, c.CategoriaID, c.NombreCategoria, p.Precio, p.Descripcion, p.CantidadDisponible
                        FROM Productos p
                        JOIN Categorias c ON p.CategoriaID = c.CategoriaID
                        WHERE p.NombreProducto LIKE @Buscar OR c.NombreCategoria LIKE @Buscar
                        ";
            }

            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("@Buscar", "%" + buscar + "%"),
                new SqlParameter("@BuscarID", buscar) // Usado solo si es un ID
            };

            DataTable dt = conexion.EjecutarConsulta(query, parametros);

            // Vincular los datos al GridView
            gvProductos.DataSource = dt;
            gvProductos.DataBind();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            // Obtenemos el texto de búsqueda del TextBox
            string buscar = txtBuscar.Text.Trim();
            BuscarProductos(buscar);
        }

        protected void btnIrOrdenar_Click(object sender, EventArgs e)
        {
            // Redirige a la página "ordenar.aspx"
            Response.Redirect("ordenar.aspx");
        }

        protected void btnSeleccionar_Command(object sender, CommandEventArgs e)
        {
            // Divide el CommandArgument para obtener los valores
            string[] valores = e.CommandArgument.ToString().Split('|');

            // Validar que haya suficientes elementos en el array
            if (valores.Length < 5)
            {
                lblMensaje.Text = "Error: El CommandArgument no tiene el formato esperado.";
                return;
            }

            // Extraer valores
            int productoID = int.Parse(valores[0]);
            string nombreProducto = valores[1];
            decimal precio = decimal.Parse(valores[2]);
            int categoriaID = int.Parse(valores[3]);
            string nombreCategoria = valores[4];

            // Simular que envías datos a otra página o sesión
            List<string> productosSeleccionados = Application["ProductosSeleccionados"] as List<string> ?? new List<string>();
            productosSeleccionados.Add($"{productoID},{nombreProducto},{precio},{categoriaID},{nombreCategoria}");
            Application["ProductosSeleccionados"] = productosSeleccionados;

            // Mostrar un mensaje en la página actual
            lblMensaje.Text = $"Producto '{nombreProducto}' de la categoría '{nombreCategoria}' (ID: {categoriaID}) seleccionado con éxito!";
        }

        protected void gvProductos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Obtener el valor del campo Precio
                var precio = e.Row.Cells[4].Text; // Asegúrate de que el índice de la celda corresponde al Precio

                decimal precioDecimal;

                // Verifica si el valor se puede convertir a decimal
                if (decimal.TryParse(precio, out precioDecimal))
                {
                    // Formatea el precio con la cultura de Honduras
                    e.Row.Cells[4].Text = precioDecimal.ToString("C2", new CultureInfo("es-HN"));
                }
            }
        }

        protected void btnInicioNav_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("Inicio.aspx");
        }

        protected void btnTablasNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Pedidos
            Response.Redirect("Tablas.aspx");
        }

        // Nueva función para actualizar la cantidad disponible
        private void ActualizarDisponible(int productoID, int cantidadDisponible)
        {
            string query = "UPDATE Productos SET CantidadDisponible = @CantidadDisponible WHERE ProductoID = @ProductoID";

            SqlParameter[] parametros = new SqlParameter[]
            {
        new SqlParameter("@CantidadDisponible", cantidadDisponible),
        new SqlParameter("@ProductoID", productoID)
            };

            conexion.EjecutarConsultaSinRetorno(query, parametros);
        }

        protected void gvProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Actualizar")
            {
                // Obtén el ProductoID desde el CommandArgument
                int productoID = Convert.ToInt32(e.CommandArgument);

                // Encuentra la fila correspondiente al Producto
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;

                // Obtén el TextBox dentro de la fila
                TextBox txtCantidad = (TextBox)row.FindControl("txtCantidad");
                string cantidadDisponibleText = txtCantidad.Text.Trim();

                // Validar que la cantidad ingresada es un número entero
                if (int.TryParse(cantidadDisponibleText, out int cantidadDisponible))
                {
                    // Llamar a la función para actualizar la disponibilidad
                    ActualizarDisponible(productoID, cantidadDisponible);

                    // Mostrar mensaje de éxito
                    lblMensaje.Text = "Disponibilidad actualizada correctamente.";

                    // Actualiza el GridView después del cambio
                    string buscar = txtBuscar.Text.Trim();
                    BuscarProductos(buscar);
                }
                else
                {
                    // Mostrar mensaje de error si la cantidad no es válida
                    lblMensaje.Text = "Por favor ingrese un número entero válido para la cantidad.";
                }
            }
            else if (e.CommandName == "Seleccionar")
            {
                // Obtén los valores desde el CommandArgument
                // Divide el CommandArgument para obtener los valores
                string[] valores = e.CommandArgument.ToString().Split('|');

                // Validar que haya suficientes elementos en el array
                if (valores.Length < 5)
                {
                    lblMensaje.Text = "Error: El CommandArgument no tiene el formato esperado.";
                    return;
                }

                // Extraer valores
                int productoID = int.Parse(valores[0]);
                string nombreProducto = valores[1];
                decimal precio = decimal.Parse(valores[2]);
                int categoriaID = int.Parse(valores[3]);
                string nombreCategoria = valores[4];

                // Simular que envías datos a otra página o sesión
                List<string> productosSeleccionados = Application["ProductosSeleccionados"] as List<string> ?? new List<string>();
                productosSeleccionados.Add($"{productoID},{nombreProducto},{precio},{categoriaID},{nombreCategoria}");
                Application["ProductosSeleccionados"] = productosSeleccionados;

                // Mostrar un mensaje en la página actual
                lblMensaje.Text = $"Producto '{nombreProducto}' de la categoría '{nombreCategoria}' (ID: {categoriaID}) seleccionado con éxito!";
            }
        }


    }
}
