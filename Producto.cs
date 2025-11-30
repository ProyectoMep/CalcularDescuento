using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcularDescuento
{
    internal class Producto
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public decimal Precio { get; set; }

        public Producto()
        {
        }

        public Producto(string nombre, string tipo, decimal precio)
        {
            Nombre = nombre;
            Tipo = tipo;
            Precio = precio;
        }
        public virtual decimal CalcularDescuento(decimal precio)
        {
            return precio * (1 - 0.05m);
        }
    
    }
}
