using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR___GoingUpAndDown__23SD___lucasknaapen
{
    public partial class Form1 : Form
    {
        int  startValueLkna = 0;
        int  actualValueLkna = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "goingupanddown";
            txbStartValuelkna.Text = Convert.ToString(actualValueLkna);
        }

        private void btnEnterStartValuelkna_Click(object sender, EventArgs e)
        {
            startValueLkna = Convert.ToInt32(txbStartValuelkna.Text);
            actualValueLkna = startValueLkna;
        }

        private void btnDecrementlkna_Click(object sender, EventArgs e)
        {
            actualValueLkna++;
            lblActualValuelkna.Text = actualValueLkna.ToString();
        }

        private void btnIncrementlkna_Click(object sender, EventArgs e)
        {
            actualValueLkna--;
            lblActualValuelkna.Text = actualValueLkna.ToString();
        }

        private void btndec10Lkna_Click(object sender, EventArgs e)
        {
            actualValueLkna = actualValueLkna - 10;
            lblActualValuelkna.Text = actualValueLkna.ToString();
        }

        private void btninc10Lkna_Click(object sender, EventArgs e)
        {
            actualValueLkna = actualValueLkna + 10;
            lblActualValuelkna.Text = actualValueLkna.ToString();
        }
    }
}
