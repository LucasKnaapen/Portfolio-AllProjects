using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR___CalculatorXS___22SD___lucasknaapen
{
    public partial class Form1 : Form
    {
        double value1lka = 0;
        double value2lka = 0;
        double resultlkna = 0;
        public Form1()
        {
            InitializeComponent();
            this.Text = "calculator";
        }

        private void btnAddlkna_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txbValue1kna.Text) || string.IsNullOrEmpty(txbValue2lkna.Text))
            {
                // Show an error message or take appropriate action
                MessageBox.Show("Both start and stop values are required.");
                return; // Exit the method to prevent further processing
            }
            value1lka = Convert.ToDouble(txbValue1kna.Text);
            value2lka = Convert.ToDouble(txbValue2lkna.Text);

            resultlkna = value1lka + value2lka;

            lblResult.Text = Convert.ToString(resultlkna);
        }

        private void btnDividelkna_Click(object sender, EventArgs e)
        {
            value1lka = Convert.ToDouble(txbValue1kna.Text);
            value2lka = Convert.ToDouble(txbValue2lkna.Text);

            resultlkna = value1lka / value2lka;

            lblResult.Text = Convert.ToString(resultlkna);
        }

        private void btnSubstractlkna_Click(object sender, EventArgs e)
        {
            value1lka = Convert.ToDouble(txbValue1kna.Text);
            value2lka = Convert.ToDouble(txbValue2lkna.Text);

            resultlkna = value1lka - value2lka;

            lblResult.Text = Convert.ToString(resultlkna);
        }

        private void btnMultiplaylkna_Click(object sender, EventArgs e)
        {
            value1lka = Convert.ToDouble(txbValue1kna.Text);
            value2lka = Convert.ToDouble(txbValue2lkna.Text);

            resultlkna = value1lka * value2lka;

            lblResult.Text = Convert.ToString(resultlkna);
        }

        private void btnPowerlkna_Click(object sender, EventArgs e)
        {
            value1lka = Convert.ToDouble(txbValue1kna.Text);
            value2lka = Convert.ToDouble(txbValue2lkna.Text);

            resultlkna = Math.Pow(value1lka, value2lka);

            lblResult.Text = Convert.ToString(resultlkna);
        }

        private void btnsquarelkn_Click(object sender, EventArgs e)
        {
            value1lka = Convert.ToDouble(txbValue1kna.Text);

            resultlkna = Math.Sqrt(value1lka);

            lblResult.Text = Convert.ToString(resultlkna);
        }
    }
}
