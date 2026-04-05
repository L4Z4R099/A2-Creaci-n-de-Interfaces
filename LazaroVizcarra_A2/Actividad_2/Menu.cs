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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void saludoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Saludo ventanaSaludo = new Saludo();
            ventanaSaludo.Show();
            this.Hide();
        }

        private void datosPersonalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InformacionPersonal ventanaInformacionPersonal = new InformacionPersonal();
            ventanaInformacionPersonal.Show();
            this.Hide();
        }

        private void operacionesBásicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Operaciones ventanaOperaciones = new Operaciones();
            ventanaOperaciones.Show();
            this.Hide();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
