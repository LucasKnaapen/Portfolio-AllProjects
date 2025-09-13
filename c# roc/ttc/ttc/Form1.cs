using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ttc
{
    public partial class Form1 : Form
    {
        private Image selectedImage;
        public Form1()
        {
            InitializeComponent();
            Panel[] specifiekePanels = { pnlRightBottomLkna, PnlBottomLkna, PnlLeftBottomLkna, PnlRightLkna, PnlMidleLkna, PnlLeftLkna, PnlRightTopLkna, PnlTopLkna, PnlLeftTopLkna };

            foreach (Panel panel in specifiekePanels)
            {
                panel.Click += Panel_Click;
            }
            pictureBox1.Click += PictureBox_Click;
            pictureBox2.Click += PictureBox_Click;
            pictureBox3.Click += PictureBox_Click();
        }

        private void PictureBox_Click(object sender, EventArgs e, Image)
        {
            this.Location = Cursor.Position;
        }
        private void Panel_Click(object sender, EventArgs e)
        {
            Panel clickedPanel = sender as Panel;
            MessageBox.Show($"Je hebt op {clickedPanel.Name} geklikt!");
        }
        private void StartBtnLkna_Click(object sender, EventArgs e)
        {

        }
    }
}
