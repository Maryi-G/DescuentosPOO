using System;
using System.Windows.Forms;
using DescuentosPOO.Clases;

namespace DescuentosPOO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("❌ El precio debe ser un número mayor que cero.");
                return;
            }

            if (cboTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de producto.");
                return;
            }

            Producto prod;

            switch (cboTipo.SelectedItem.ToString())
            {
                case "Tecnología":
                    prod = new Tecnologia(nombre, precio);
                    break;

                case "Alimento":
                    prod = new Alimento(nombre, precio);
                    break;

                default:
                    prod = new General(nombre, precio);
                    break;
            }

            decimal final = prod.CalcularDescuento();

            MessageBox.Show($"💲 Precio final: {final:C}");
        }
    }
}
