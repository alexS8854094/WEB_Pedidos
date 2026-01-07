using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubCATV_P.Models
{
    public class DetallePedido
    {
        public int DetalleID { get; set; }
        public int PedidoID { get; set; }
        public int ProductoID { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}