using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR__StartScreenWithPictures__22SD__Lucas_Knaapen
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_load(object sender, EventArgs e)
        {
            pbxEschersReptilesLkna.Left = pbxMovingPicturesLkna.Left;
            btnBackPictureLkna.Left = btnMovingPicturesLkna.Left;

            pbxEschersReptilesLkna.Visible = false;
            btnAboutLkna.Visible=false;
            btnBackPictureLkna.Visible=false;
            

            this.Width = pbxEschersReptilesLkna.Width + 500;
        }
        private void btnMovingPicturesLkna_Click(object sender, EventArgs e)
        {
            pbxMovingPicturesLkna.Visible = false;
            btnMovingPicturesLkna.Visible = false;

            pbxEschersReptilesLkna.Visible = true;
            btnAboutLkna.Visible = true;
            btnBackPictureLkna.Visible = true;
        }
        private void btnAboutLkna_click(object sender, EventArgs e)
        {
            MessageBox.Show("Created by: lucas", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnBackPictureLkna_Click(object sender, EventArgs e) 
        {
            pbxMovingPicturesLkna.Visible = true;
            btnMovingPicturesLkna.Visible = true;

            pbxEschersReptilesLkna.Visible = true;
            btnAboutLkna.Visible = true;
            btnBackPictureLkna.Visible = false;
        }

    }
}
