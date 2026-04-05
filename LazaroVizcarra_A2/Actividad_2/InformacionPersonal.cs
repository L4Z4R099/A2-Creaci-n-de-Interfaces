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
    public partial class InformacionPersonal : Form
    {
        public InformacionPersonal()
        {
            InitializeComponent();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            comboBox2.Visible = radioButton3.Checked;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            comboBox3.Visible = radioButton5.Checked;
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            comboBox4.Visible = radioButton7.Checked;
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            comboBox5.Visible = radioButton9.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tus datos personales han sido guardados exitosamente en el sistema.", "Guardado exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Actividad_2.Menu principal = new Actividad_2.Menu();
            principal.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tus datos clínicos y antecedentes médicos han sido guardados exitosamente.", "Registro Clínico", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Actividad_2.Menu principal = new Actividad_2.Menu();
            principal.Show();
            this.Close();
        }
    }
}
