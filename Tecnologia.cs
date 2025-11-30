using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcularDescuento
{
    internal class Tecnologia : Producto
    {
        public override decimal CalcularDescuento(decimal precio)
        {
            return precio * (1 - 0.1m);
        }
    }
}
