using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR___ComboBoxAndColor___23SD___lucasknaapen
{
    public partial class Form1 : Form
    {
        int m_selectedIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Select color";
            cbbSelectColorNumberlkna.SelectedIndex = 0;
        }
        private void cbbSelectColorNumberlkna_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeBackGrounColor();
        }
        private void ChangeBackGrounColor()
        {
            m_selectedIndex = cbbSelectColorNumberlkna.SelectedIndex;

            switch (m_selectedIndex)
            {
                case 0: this.BackColor = Color.LightGray;
                    break;
                case 1:
            
                this.BackColor = Color.Red;
                    break;
                case 2:
                            this.BackColor = Color.Blue;
                    break;
                case 3:
            
                this.BackColor = Color.Green;
                    break;

                    case 4:
            
                this.BackColor = Color.Cyan;
                    break;
                case 5:

                    this.BackColor = Color.Yellow;
                    break;
                case 6:

                    this.BackColor = Color.Magenta;
                    break;
            }

            lblColorlkna.Text = this.BackColor.ToString();
            lblSelectedIndexlkna.Text = cbbSelectColorNumberlkna.SelectedIndex.ToString();
            lblTextlkna.Text = cbbSelectColorNumberlkna.Text;

        }
    }
}
