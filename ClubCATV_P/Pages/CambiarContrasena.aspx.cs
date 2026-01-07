using ClubCATV_P.DAL;
using ClubCATV_P.Models;
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ClubCATV_P.Pages
{
    public partial class CambiarContrasena : System.Web.UI.Page
    {
        UsuariosDAL usuarioDAL = new UsuariosDAL();

        protected void btnCambiarContrasena_Click(object sender, EventArgs e)
        {
            // Obtener el nombre de usuario ingresado
            string nombreUsuario = txtNombreUsuario.Text.Trim();

            // Buscar el usuario en la base de datos
            Usuario usuario = usuarioDAL.ObtenerUsuarios().Find(u => u.NombreUsuario == nombreUsuario);

            if (usuario != null)
            {
                // Validar que la nueva contraseña y la confirmación coinciden
                if (txtNuevaContrasena.Text == txtConfirmarContrasena.Text)
                {
                    // Actualizar la contraseña en la base de datos
                    usuario.Contrasena = txtNuevaContrasena.Text; // No olvides encriptar la nueva contraseña
                    usuarioDAL.ActualizarUsuario(usuario);

                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = "Contraseña cambiada exitosamente.";
                }
                else
                {
                    lblMensaje.Text = "La nueva contraseña y la confirmación no coinciden.";
                }
            }
            else
            {
                lblMensaje.Text = "Usuario no encontrado.";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Este método se ejecuta cuando la página se carga
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("login.aspx");
        }
    }
}
