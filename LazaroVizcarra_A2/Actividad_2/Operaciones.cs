using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class Operaciones : Form
    {
        public Operaciones()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtNum1.Text);
                double n2 = double.Parse(txtNum2.Text);
                double n3 = double.Parse(txtNum3.Text);
                double n4 = double.Parse(txtNum4.Text);
                double n5 = double.Parse(txtNum5.Text);
                double n6 = double.Parse(txtNum6.Text);

                double suma = n1 + n2 + n3 + n4 + n5 + n6;
                textBox1.Text = suma.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, asegúrate de ingresar números en todas las casillas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtNum1.Text);
                double n2 = double.Parse(txtNum2.Text);
                double n3 = double.Parse(txtNum3.Text);
                double n4 = double.Parse(txtNum4.Text);
                double n5 = double.Parse(txtNum5.Text);
                double n6 = double.Parse(txtNum6.Text);

                double resta = n1 - n2 - n3 - n4 - n5 - n6;
                textBox1.Text = resta.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, asegúrate de ingresar números en todas las casillas.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtNum1.Text);
                double n2 = double.Parse(txtNum2.Text);
                double n3 = double.Parse(txtNum3.Text);
                double n4 = double.Parse(txtNum4.Text);
                double n5 = double.Parse(txtNum5.Text);
                double n6 = double.Parse(txtNum6.Text);

                double multi = n1 * n2 * n3 * n4 * n5 * n6;
                textBox1.Text = multi.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, asegúrate de ingresar números en todas las casillas.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtNum1.Text);
                double n2 = double.Parse(txtNum2.Text);
                double n3 = double.Parse(txtNum3.Text);
                double n4 = double.Parse(txtNum4.Text);
                double n5 = double.Parse(txtNum5.Text);
                double n6 = double.Parse(txtNum6.Text);

                double div = n1 / n2 / n3 / n4 / n5 / n6;
                textBox1.Text = div.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, asegúrate de ingresar números en todas las casillas.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            txtNum3.Clear();
            txtNum4.Clear();
            txtNum5.Clear();
            txtNum6.Clear();
            textBox1.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Menu principal = new Menu();
            principal.Show();
            this.Close();
        }
    }
}
