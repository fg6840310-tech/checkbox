using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmcheckpos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            int total = 0;
            string servcios = "";
            if (chkagua.Checked )
            {
                total += 15;
                servcios = "Agua";

            }
            if (chkrefresco.Checked)
            {
                total += 25;
                servcios = "Refresco";

            }
            if (chkchocolate.Checked)
            {
                total += 35;
                servcios = "Chocolate";

            }

            MessageBox.Show("Servicios seleccionado "
                + servcios + "\nTotal a pagar " +
                total,"Uso checkbox ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);


        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            chkagua.Checked = false;
            chkchocolate.Checked = false;
            chkrefresco.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            chkagua.Checked = true;
            chkchocolate.Checked = true;
            chkrefresco.Checked = true;
        }
    }
}
