namespace DescuentosPOO.Clases
{
    public class General : Producto
    {
        public General(string nombre, decimal precio)
            : base(nombre, precio) { }

        public override decimal CalcularDescuento()
        {
            return Precio * 0.95m; // 5% descuento
        }
    }
}
