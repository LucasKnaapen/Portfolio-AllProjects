using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR___random___22SD_lucasknappen
{
    public partial class Form1 : Form
    {
        Random generateRandomValue = new Random();
        int maxvalue = 0;
        int randomvalue = 0;
        int minvalue = 0;
        public Form1()
        {
            InitializeComponent();
            this.Text = "randomizer";
        }

        private void btnRandomize_Click(object sender, EventArgs e)
        {
            maxvalue = Convert.ToInt32(txbMaxValue.Text);
            minvalue = Convert.ToInt32(txbMinValue.Text);

            randomvalue = generateRandomValue.Next(minvalue, maxvalue);

            lblRandomValue.Text = randomvalue.ToString();

            MessageBox.Show("the random value is" + randomvalue.ToString());
        }
    }
}
