using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalcularDescuento
{
    public partial class Form1 : Form
    {
        private Producto producto = new Producto();
        private Tecnologia tecnologia = new Tecnologia();
        private Alimento alimento = new Alimento();
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ResultadoButton_Click(object sender, EventArgs e)
        {
            string nombre = Nombre.Text;
            

            if (nombre == "" || nombre == null) 
            { 
                MessageBox.Show("Ingresa un nombre valido"); 
                return;
             };

            string tipo = Tipo.Text;

            try { 
                decimal precio = int.Parse(Precio.Text);

                switch (tipo)
                {
                    case "Tecnología":
                        decimal resultado = tecnologia.CalcularDescuento(precio);
                        MessageBox.Show($"El precio con descuento aplicado es de {resultado:C}");
                        break;
                    case "Alimento":
                        decimal resultado2 = alimento.CalcularDescuento(precio);
                        MessageBox.Show($"El precio con descuento aplicado es de {resultado2:C}");
                        break;
                    default:
                        decimal resultado3 = producto.CalcularDescuento(precio);
                        MessageBox.Show($"El precio con descuento aplicado es de {resultado3:C}");
                        break;
                }
            } catch { 
                MessageBox.Show("Intenta nuevamente, ingresando un valor válido"); 
            };
        }

        private void NameProduct_Click(object sender, EventArgs e)
        {
        }

        private void TipoProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void Price_Click(object sender, EventArgs e)
        {
        }
    }
}
