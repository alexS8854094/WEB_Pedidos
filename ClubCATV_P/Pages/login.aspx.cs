using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClubCATV_P.DAL;
using System.Web.Configuration;


namespace ClubCATV_P.Pages
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


        }


        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contrasena = txtContrasena.Text;

            string conexion = WebConfigurationManager.ConnectionStrings["RestauranteDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("ValidarUsuario", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@NombreUsuario", usuario);
                        cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Read();

                                // Guardar información en la sesión (si lo necesitas)
                                Session["UsuarioID"] = reader["UsuarioID"];
                                Session["NombreCompleto"] = reader["NombreCompleto"];
                                Session["Rol"] = reader["Rol"];

                                // Redirigir a la página Ordenar
                                Response.Redirect("Inicio.aspx");
                            }
                            else
                            {
                                lblMensaje.Text = "Usuario o contraseña incorrectos.";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error en la conexión: " + ex.Message;
                }
            }
        }

        protected void btnCrearUsu_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("AgregarUsuario.aspx");
        }
        protected void btnCambiUsu_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ordenar
            Response.Redirect("CambiarContrasena.aspx");
        }
    }
}