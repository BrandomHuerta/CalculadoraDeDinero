using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GeneradorDeCuentos
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            // Este mensaje se mostrara cada vez que se inicie el programa
            MessageBox.Show("Por favor, ingrese los datos a calcular.\nTambien se aceptan decimales", "Bienvenido a la calculadora de dinero", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
                //Creacion de la matriz
            {
                TextBox[,] matriz = new TextBox[3, 3]
                {
                    { txt00, txt01, txt02 },
                    { txt10, txt11, txt12 },
                    { txt20, txt21, txt22 }
                };
                decimal suma = 0;

                //se recorre la matriz
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        //aqui se convierte el texto en decimal y se acumula
                        suma += Convert.ToDecimal(matriz[i, j].Text);
                    }
                }
                //mostramos el resultado
                lblResultado.Text = "El total es: $" + suma.ToString("0.##");
            }
            catch
            {
                MessageBox.Show("Por favor, ingrese solo numeros (pueden ser en decimal)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
