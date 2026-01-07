using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubCATV_P.Models
{
    public class Producto
    {
        public int ProductoID { get; set; }
        public string NombreProducto { get; set; }
        public int CategoriaID { get; set; }
        public decimal Precio { get; set; } = 0;
        public string Descripcion { get; set; }
        public bool Estado { get; set; }
    }

}