using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gamelogic
{
    public partial class Form1 : Form
    {
        PictureBox pcbFrom = null;
        PictureBox pcbTo = null;

        Color notSelectableColor = Color.Gray;
        Color SelectableColor = Color.Transparent;
        Color playerOneColor = Color.Red;
        Color playerTwoColor = Color.Blue;
        Color winnerColor = Color.Orange;
        Color allowDropColor = Color.Green;

        Color playerTurnColor;

        string playerTurn = "";
        GroupBox selectedGroupbox = null;
        Random randomGenerator = new Random();
        int championsPickedCount = 0;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            btnFight.Enabled = false;

            foreach (PictureBox pictureBox in gbxChampions.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor = notSelectableColor;
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }

            foreach (PictureBox pictureBox in gbxPlayerOne.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor = playerOneColor;
                pictureBox.AllowDrop = true;
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }

            foreach (PictureBox pictureBox in gbxPlayerTwo.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor = playerTwoColor;
                pictureBox.AllowDrop = true;
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            //RestartGame();
        }

        public void EnableNotPickedChampions()
        {
            foreach (PictureBox pictureBox in gbxChampions.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor = SelectableColor;
            }
        }

        public void DisableAllChampions()
        {
            foreach (PictureBox pictureBox in gbxChampions.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor = notSelectableColor;
            }
        }

        public void ChangeTurns()
        {
            if (playerTurn == "playerOne")
            {

            }
        }
        private void pcbAllChampions_mouseDown(object sender, MouseEventArgs e)
        {

        }

        private void pcbAllPlayers_DragDrop(object sender, DragEventArgs e)
        {

        }

        private void pcbAllPlayer_DragOver(object sender, DragEventArgs e)
        {

        }

    }
}
