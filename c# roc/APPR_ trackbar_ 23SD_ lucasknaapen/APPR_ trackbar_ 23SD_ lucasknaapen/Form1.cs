using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR__trackbar__23SD__lucasknaapen
{
    public partial class Form1 : Form
    {
        int maximumValueLkna = 0;
        int actualValueLkna = 0;
        int absoluteDistanceLkna = 0;
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = Application.ProductName;

            MessageBox.Show("This application shows how to handle values higher than the maximum of a trackbar. \n","About this application..",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnsetLkna_Click(object sender, EventArgs e)
        {
            try
            {
                maximumValueLkna = Convert.ToInt32(txbrangeLkna.Text);
                trbactualLkna.Maximum = maximumValueLkna;
                label1.Text = maximumValueLkna.ToString();

                pgbactualvalueLkna.Maximum = maximumValueLkna * 2;
            }
            catch 
            {
                if (DialogResult.OK == MessageBox.Show("the value you entered in not valid. \n\n do you want to set the default",
                    "Liit is not set", MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                {
                    maximumValueLkna = 11;
                    txbrangeLkna.Text = maximumValueLkna.ToString();
                    trbactualLkna.Maximum = maximumValueLkna;
                    label1.Text = maximumValueLkna.ToString();

                    pgbactualvalueLkna.Maximum = maximumValueLkna * 2;
                }
            }
        }

        private void btnupLkna_Click(object sender, EventArgs e)
        {
            actualValueLkna = actualValueLkna + 1;
            UpdateView();
        }

        private void btndownLkna_Click(object sender, EventArgs e)
        {
            actualValueLkna = actualValueLkna - 1;
            UpdateView();
        }
        private void UpdateView()
        {
           lblprogressLkna.ForeColor = Color.Black;
           if (actualValueLkna == trbactualLkna.Maximum)
            {
                trbactualLkna.Value = actualValueLkna;
                lblprogressLkna.Text = "touch down!";
                lblprogressLkna.ForeColor = Color.Green;
            }
           else if (actualValueLkna > trbactualLkna.Maximum)
            {
                trbactualLkna.Value = trbactualLkna.Maximum - (actualValueLkna - trbactualLkna.Maximum);
                if (trbactualLkna.Value == 0)
                {
                    lblprogressLkna.Text = "warning";
                    MessageBox.Show("increasing the vaue will generate an exeption", "warning", MessageBoxButtons.OK);
                }
                else
                {
                    lblprogressLkna.Text = "higher";
                }
            }
           else
            {
                trbactualLkna.Value = actualValueLkna;
                lblprogressLkna.Text = "lower";
            }
            absoluteDistanceLkna = trbactualLkna.Maximum - trbactualLkna.Value;
            lblabsolutedistancelkna.Text = absoluteDistanceLkna.ToString();

            pgbactualvalueLkna.Value = actualValueLkna;
            lblactuelvalueLkna.Text = actualValueLkna.ToString();
        }


    }
}
