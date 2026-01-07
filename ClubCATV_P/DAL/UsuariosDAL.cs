using ClubCATV_P.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ClubCATV_P.DAL
{
    public class UsuariosDAL
    {
        private ConexionDB conexion = new ConexionDB();

        public List<Usuario> ObtenerUsuarios()
        {
            List<Usuario> usuarios = new List<Usuario>();
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Usuarios", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    usuarios.Add(new Usuario
                    {
                        UsuarioID = (int)reader["UsuarioID"],
                        NombreUsuario = reader["NombreUsuario"].ToString(),
                        Contrasena = reader["Contrasena"].ToString(),
                        Rol = reader["Rol"].ToString(),
                        FechaRegistro = (DateTime)reader["FechaRegistro"],
                        NombreCompleto = reader["NombreCompleto"].ToString() // Nuevo campo
                    });
                }
            }
            return usuarios;
        }


        public void AgregarUsuario(Usuario usuario)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Usuarios (NombreCompleto, NombreUsuario, Contrasena, Rol, FechaRegistro) VALUES (@NombreCompleto, @NombreUsuario, @Contrasena, @Rol, @FechaRegistro)", conn);
                cmd.Parameters.AddWithValue("@NombreCompleto", usuario.NombreCompleto); // Nuevo campo
                cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                cmd.Parameters.AddWithValue("@Contrasena", usuario.Contrasena); // Encripta antes de guardar
                cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
                cmd.Parameters.AddWithValue("@FechaRegistro", usuario.FechaRegistro);
                cmd.ExecuteNonQuery();
            }
        }
        public void ActualizarUsuario(Usuario usuario)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Usuarios SET Contrasena = @Contrasena WHERE UsuarioID = @UsuarioID", conn);
                cmd.Parameters.AddWithValue("@Contrasena", usuario.Contrasena); // Encriptar antes de guardar
                cmd.Parameters.AddWithValue("@UsuarioID", usuario.UsuarioID);
                cmd.ExecuteNonQuery();
            }
        }


    }
}
