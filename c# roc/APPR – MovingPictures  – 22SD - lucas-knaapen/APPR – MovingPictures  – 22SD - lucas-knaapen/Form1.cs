using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR___MovingPictures____22SD___lucas_knaapen
{
    public partial class Form1 : Form
    {
        int timerInterval = 100;
        bool racerResetted = true;
        bool racerFinshed = false;
        int racingTime = 0;
        int racerPosition = 7;
        public Form1()
        {
            InitializeComponent();
            this.Text = "this picture is moving";
        }

        private void btnStartLkna_Click(object sender, EventArgs e)
        {
            try
            {
                timerInterval = Convert.ToInt32(txbTimerIntervalLkna.Text);
                tmrMain.Interval = timerInterval;
                if(racerResetted == false)
                {
                    MessageBox.Show("Reset the timer first", "ERROR");
                }
                else
                {
                    if(timerInterval > 10)
                    {
                        MessageBox.Show("Timer vlue is to high");
                    }
                    else
                    {
                        tmrMain.Enabled = true;
                    }
                }
            }
            catch
            {
                MessageBox.Show("the entered timer interval must be a integer value", "ERROR");
            }
        }

        private void btnResetLkna_Click(object sender, EventArgs e)
        {
            ResetRacer();

            UpdateView();
        }

        void ResetRacer()
        {
            racerResetted = true;
            racerFinshed = false;
            racingTime = 0;
            racerPosition = 7;
        }

        void UpdateView()
        {
            lblFinishLkna.Text = racerFinshed.ToString();
            lblRaceTimeLkna.Text = racingTime.ToString();
            lblRacerPositionLkna.Text = racerPosition.ToString();

            pbxMovingPictureLkna.Left = racerPosition;
        }

        private void tmrMain_Tick(object sender, EventArgs e)
        {
            if (racerResetted == false)
            {
                MessageBox.Show("Reset the timer first", "ERROR");
            }
            else
            {
                racerPosition++;
                racingTime++;

                if(racerPosition > pnlFinishLineLkna.Left + 5)
                {
                    racerFinshed = true;
                    racerResetted = false;
                    tmrMain.Enabled = false;
                }
                UpdateView();
            }
        }
    }
}
