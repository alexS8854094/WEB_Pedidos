using ClubCATV_P.DAL;
using ClubCATV_P.Models;
using System;
using System.Web.UI;

namespace ClubCATV_P.Pages
{
    public partial class usuarios : System.Web.UI.Page
    {
        UsuariosDAL usuarioDAL = new UsuariosDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUsuarios();
            }
        }

        protected void btnCargarUsuarios_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            var usuarios = usuarioDAL.ObtenerUsuarios();
            GridViewusuarios.DataSource = usuarios;
            GridViewusuarios.DataBind();
        }

        protected void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            // Verifica si se seleccionó un rol válido
            if (ddlRol.SelectedValue == "")
            {
                Response.Write("<script>alert('Por favor, seleccione un rol.');</script>");
                return;
            }

            Usuario nuevoUsuario = new Usuario
            {
                NombreCompleto = txtNombreCompleto.Text,
                NombreUsuario = txtNombreUsuario.Text,
                Contrasena = txtContrasena.Text, // Encripta si es necesario
                Rol = ddlRol.SelectedValue, // Usar el valor seleccionado del DropDownList
                FechaRegistro = DateTime.Now
            };

            usuarioDAL.AgregarUsuario(nuevoUsuario);

            // Limpiar los campos después de agregar el usuario
            txtNombreCompleto.Text = string.Empty;
            txtNombreUsuario.Text = string.Empty;
            txtContrasena.Text = string.Empty;
            ddlRol.SelectedIndex = 0; // Resetear el DropDownList

            // Recargar la lista de usuarios
            CargarUsuarios();

            // Mensaje de confirmación
            Response.Write("<script>alert('Usuario agregado exitosamente');</script>");
        }
    }
}
