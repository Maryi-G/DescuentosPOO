using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DescuentosPOO.Clases
{
    public class Tecnologia : Producto
    {
        public Tecnologia(string nombre, decimal precio)
            : base(nombre, precio) { }

        public override decimal CalcularDescuento()
        {
            return Precio * 0.90m; // 10% descuento
        }
    }
}
