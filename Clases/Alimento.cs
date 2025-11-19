namespace DescuentosPOO.Clases
{
    public class Alimento : Producto
    {
        public Alimento(string nombre, decimal precio)
            : base(nombre, precio) { }

        public override decimal CalcularDescuento()
        {
            return Precio * 0.98m; // 2% descuento
        }
    }
}
