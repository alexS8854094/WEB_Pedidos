using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubCATV_P.Models
{
    public class Pedidos
    {
        public int PedidosID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime fecha { get; set; }
        public float Total { get; set; }
        public string Estado { get; set; }
    }
}