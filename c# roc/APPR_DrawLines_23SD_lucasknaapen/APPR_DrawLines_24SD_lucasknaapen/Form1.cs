using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR_DrawLines_24SD_lucasknaapen
{
    public partial class Form1 : Form
    {
        int xNewPos;
        int yNewPos;
        int xPreviousPos;
        int yPreviousPos;

        int xToPos;
        int yToPos;
        int xFromPos;
        int yFromPos;
        int yToPos1;

        Random CreateRandomValue = new Random();

        System.Drawing.Pen DrawingPen = new System.Drawing.Pen(System.Drawing.Color.DarkBlue, 1f);
        System.Drawing.Pen DrawingPen1 = new System.Drawing.Pen(System.Drawing.Color.Red, 1f);

        System.Drawing.Graphics formGraphics;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitGraph();
            InitGlobals();
        }

        private void InitGraph()
        {
            formGraphics = pnlCanvasLkna.CreateGraphics();
            DrawingPen.Width = 1;
            DrawingPen1.Width = 1;
        }

        private void InitGlobals()
        {
            xNewPos = pnlCanvasLkna.Left;
            yNewPos = pnlCanvasLkna.Height;
            xPreviousPos = pnlCanvasLkna.Left;
            yPreviousPos = pnlCanvasLkna.Height;
        }


        private void DrawGraphHortizontally()
        {
            if (xToPos < pnlCanvasLkna.Width - 10)
            {
                int randomValue = CreateRandomValue.Next(-1, pnlCanvasLkna.Height);
                int randomValue1 = CreateRandomValue.Next(-1, pnlCanvasLkna.Height);

                xToPos = xToPos + 1;
                yToPos = randomValue;
                yToPos1 = randomValue1;

                formGraphics.DrawLine(DrawingPen, xFromPos, yFromPos, xToPos, yToPos);
                formGraphics.DrawLine(DrawingPen1, xFromPos, yFromPos, xToPos, yToPos1);

                xFromPos = xToPos;
                yFromPos = yToPos;

            }
                else 
                {
                    lblStatusLkna.Text = "the end";
                }
        }

        private void btnDrawGraphLkna_Click(object sender, EventArgs e)
        {
            tmrGraphLkna.Enabled = true;

            lblStatusLkna.Text = "running";
        }

        private void tmrGraphLkna_Tick(object sender, EventArgs e)
        {
            DrawGraphHortizontally();
        }

        private void pnlCanvasLkna_MouseMove(object sender, MouseEventArgs e)
        {
            string m_x;
            string m_y;

            m_x = Convert.ToString(Cursor.Position.X - this.Left - 17);
            m_y = Convert.ToString(Cursor.Position.X - this.Left - 41);

            lblXPositionLkna.Text = m_x;
            lblyPositionLkna.Text = m_y;
        }

        private void btnRefreshLkna_Click(object sender, EventArgs e)
        {
            Refresh();
        }
    }
}
