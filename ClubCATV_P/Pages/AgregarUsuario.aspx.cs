using ClubCATV_P.DAL;
using ClubCATV_P.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ClubCATV_P.Pages
{
    public partial class AgregarUsuario : System.Web.UI.Page
    {
        UsuariosDAL usuarioDAL = new UsuariosDAL();
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Usuario nuevoUsuario = new Usuario
            {
                NombreUsuario = txtNombreUsuario.Text,
                Contrasena = txtContrasena.Text, // Asegúrate de encriptar
                Rol = "Usuario", // Valor fijo
                FechaRegistro = DateTime.Now,
                NombreCompleto = txtNombreCompleto.Text,
            };

            usuarioDAL.AgregarUsuario(nuevoUsuario);
            Response.Write("<script>alert('Usuario agregado exitosamente');</script>");
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("login.aspx");
        }
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}