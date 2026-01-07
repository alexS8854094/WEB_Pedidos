using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubCATV_P.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }
        public string Rol { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string NombreCompleto { get; set; } // Nuevo campo
    }
}