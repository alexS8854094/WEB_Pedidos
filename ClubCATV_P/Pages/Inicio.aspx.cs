using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace ClubCATV_P.Pages
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar el rol del usuario desde la sesión o la base de datos
                string rolUsuario = Session["Rol"] as string; // Asegúrate de asignar este valor al iniciar sesión

                // Controlar la visibilidad de los botones según el rol
                MostrarOpcionesPorRol(rolUsuario);
            }
            if (!IsPostBack)
            {
                if (Session["NombreCompleto"] != null)
                {
                    lblUsuario.Text = Session["NombreCompleto"].ToString();
                }
                else
                {
                    lblUsuario.Text = "Bienvenido, Invitado";
                }
            }
            if (!IsPostBack && Session["NombreCompleto"] != null)
            {
                string nombreCompleto = Session["NombreCompleto"].ToString();
                ClientScript.RegisterStartupScript(this.GetType(), "mostrarModal", $"mostrarModal('{nombreCompleto}');", true);
            }

        }

        private void MostrarOpcionesPorRol(string rol)
        {
            // Ocultar todos los botones inicialmente
            btnHistorialNav.Visible = false;
            btnOrdenarNav.Visible = false;
            btnMenuNav.Visible = false;
            Button1.Visible = false; // Agregar Comida
            Button2.Visible = false; // Buscar
            Button3.Visible = false; // Pedidos
            Button4.Visible = false; // Usuarios
            Button5.Visible = false; // Bitacora

            // Mostrar opciones según el rol
            switch (rol)
            {
                case "Usuario":
                    btnHistorialNav.Visible = true;
                    btnOrdenarNav.Visible = true;
                    btnMenuNav.Visible = true;
                    break;

                case "Operador":
                    btnOrdenarNav.Visible = true;
                    btnMenuNav.Visible = true;
                    Button1.Visible = true; // Agregar Comida
                    Button2.Visible = true; // Buscar
                    Button3.Visible = true; // Pedidos
                    Button5.Visible = true;
                    break;

                case "Admin":
                    btnHistorialNav.Visible = true;
                    btnOrdenarNav.Visible = true;
                    btnMenuNav.Visible = true;
                    Button1.Visible = true; // Agregar Comida
                    Button2.Visible = true; // Buscar
                    Button3.Visible = true; // Pedidos
                    Button4.Visible = true; // Usuarios
                    Button5.Visible = true; // Bitacora
                    break;

                default:
                    // Si no tiene un rol válido, no mostramos ningún botón
                    break;
            }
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
        protected void btnHistorialNav_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("Historial.aspx");
        }

        protected void btnAgregarNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Agregar Comida
            Response.Redirect("AgregarComida.aspx");
        }

        protected void btnBuscarNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Buscar
            Response.Redirect("buscar_productos.aspx");
        }

        protected void btnTablasNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Pedidos
            Response.Redirect("Tablas.aspx");
        }

        protected void btnUsuarioNav_Click(object sender, EventArgs e)
        {
            // Lógica para el botón Usuarios
            Response.Redirect("usuarios.aspx");
        }
        protected void btnBitacoraNav_Click(object sender, EventArgs e)
        {
            // Redirige a la página del menú
            Response.Redirect("Bitacora.aspx");
        }
    }

    

}