using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace chesPiecesAreChesPieces
{
    public partial class Form1 : Form
    {
        Pieces currentPiece = null;
        PictureBox pcbFrom = null;
        PictureBox pcbTo = null;
        int horizontal = 0;
        int vertical = 0;
        string pieceOptions = "";
        List<Board> boardList = new List<Board>();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (PictureBox pictureBox in gbxPlayingField.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor = Color.LightGray;
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox.AllowDrop = true;
            }

            boardList.Clear();
            boardList.Add(new Board(1, 1, "pcbOne"));
            boardList.Add(new Board(2, 1, "pcbTwo"));
            boardList.Add(new Board(3, 1, "pcbThree"));
            boardList.Add(new Board(1, 2, "pcbFour"));
            boardList.Add(new Board(2, 2, "pcbFive"));
            boardList.Add(new Board(3, 2, "pcbSix"));
            boardList.Add(new Board(1, 3, "pcbSeven"));
            boardList.Add(new Board(2, 3, "pcbEight"));
            boardList.Add(new Board(3, 3, "pcbNine"));
        }

        private void btnStartRook_Click(object sender, EventArgs e)
        {
            ClearAllImagesFromPlayingField();
            currentPiece = new Pieces("Rook");
            currentPiece.SetLocation(1, 1);

            Bitmap bm = new Bitmap("C:\\troep\\WhatsApp Image 2024-06-19 at 09.02.55_a7fcd1f0.jpg");
            pictureBox1.Image = bm;
        }
        private void btnKnightLkna_Click(object sender, EventArgs e)
        {
            ClearAllImagesFromPlayingField();
            currentPiece = new Pieces("Knight");
            currentPiece.SetLocation(1, 1);

            Bitmap bm = new Bitmap("C:\\troep\\kut\\WhatsApp Image 2024-03-13 at 09.51.57_54d063bb.jpg");
            pictureBox1.Image = bm;
        }

        private void pcbAll_MouseDown(object sender, MouseEventArgs e)
        {
            ClearBoardcollors();
            pcbFrom = (PictureBox)sender;

            if (pcbFrom.Image != null)
            {
                GetBoardoptions();
                UpdateBoardpiecesLocations();
                pcbFrom.DoDragDrop(pcbFrom.Image, DragDropEffects.Copy);
            }
        }

        private void pcbAll_DragDrop(object sender, DragEventArgs e)
        {
            pcbTo = (PictureBox)sender;
            Image getPictue = (Bitmap)e.Data.GetData(DataFormats.Bitmap);

            horizontal = Convert.ToInt32(pcbTo.Tag.ToString().Substring(0, 1));
            vertical = Convert.ToInt32(pcbTo.Tag.ToString().Substring(1, 1));
            currentPiece.SetLocation(horizontal, vertical);

            pcbTo.Image = getPictue;

            pcbFrom.Image = null;
            ClearBoardcollors();
        }

        private void pcbAll_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Bitmap) && ((PictureBox)sender).BackColor == Color.Green)
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        public void GetBoardoptions()
        {
            pieceOptions = "";
            foreach (Board board in boardList)
            {
                if (currentPiece != null)
                {
                    pieceOptions += currentPiece.GetMoveOptions(board.GetHorizontal(), board.GetVertical());
                }
            }
        }

        public void UpdateBoardpiecesLocations()
        {
            for (int i = 0; i < pieceOptions.Length; i += 2)
            {
                foreach (PictureBox pictureBox in gbxPlayingField.Controls.OfType<PictureBox>())
                {
                    if (pictureBox.Tag.ToString() == pieceOptions[i].ToString() + pieceOptions[i + 1].ToString() && pictureBox.Image == null)
                    {
                        pictureBox.BackColor = Color.Green;
                    }
                }
            }
        }

        public void ClearAllImagesFromPlayingField()
        {
            foreach (PictureBox pictureBox in gbxPlayingField.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor = Color.LightGray;
                pictureBox.Image = null;
            }
        }

        public void ClearBoardcollors()
        {
            foreach (PictureBox pictureBox in gbxPlayingField.Controls.OfType<PictureBox>())
            {
                pictureBox.BackColor= Color.LightGray;
            }
        }

    }
}
