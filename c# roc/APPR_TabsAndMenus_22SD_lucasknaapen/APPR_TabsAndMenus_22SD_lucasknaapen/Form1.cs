using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR_TabsAndMenus_22SD_lucasknaapen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tbcMainLkna.Appearance = TabAppearance.FlatButtons;
            tbcMainLkna.ItemSize = new Size(0, 1);
            tbcMainLkna.SizeMode = TabSizeMode.Fixed;

            this.Text = "TabSizeMode and menu's";
        }

        private void msiTamAboutLkna_Click(object sender, EventArgs e)
        {
            MessageBox.Show("created by lucas", "about..",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void msiTamQuitLkna_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to close the application", "Quit?", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
            {
                Application.Exit();
            }
            else 
            {
                MessageBox.Show("moving on..", "second thoughts", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void msiViewRedLkna_Click(object sender, EventArgs e)
        {
            tbcMainLkna.SelectedTab = tbpRedLkna;
            tbpRedLkna.BackColor = Color.Red;
        }

        private void msiViewGreenLkna_Click(object sender, EventArgs e)
        {
            tbcMainLkna.SelectedTab = tbpGreenLkna;
            tbpGreenLkna.BackColor = Color.Green;
        }

        private void msiViewBlueLkna_Click(object sender, EventArgs e)
        {
            tbcMainLkna.SelectedTab = tbpBlueLkna;
            tbpBlueLkna.BackColor = Color.Blue;
        }

        private void yellowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tbcMainLkna.SelectedTab = tbpYellowLkna;
            tbpYellowLkna.BackColor = Color.Yellow;
        }
    }
}
