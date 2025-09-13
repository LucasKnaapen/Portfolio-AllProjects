using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR_ShootingPictures_23sd_LucasKnaapen
{
    public partial class Form1 : Form
    {
        bool racerResseted = true;
        bool racerFinished = false;
        bool racerStarted = false;
        int racerTime = 0;
        int racerPosition = 15;

        int speedUpSteps = 0;

        string pressedKey = "";
        int flakVertPosition = 0;
        int flakHorizPosition = 0;


        public Form1()
        {
            InitializeComponent();

            // Set the minimum value of the trackbar to 1
            trbMainIntervalLkna.Minimum = 1;

            // Set other initializations
            tmrMain.Interval = trbMainIntervalLkna.Value;
            speedUpSteps = Convert.ToInt32(numSpeedUpLkna.Value);
            flakHorizPosition = pnlFlakBatteryLkna.Left - 20;
            flakVertPosition = pnlFlakBatteryLkna.Top;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //interval timer = trb
        }

        private void btnStartMovingLkna_Click(object sender, EventArgs e)
        {
            Random generateRandomTopPosition = new Random();

            if (racerResseted == true)
            {
                racerStarted = true;

                pbxFlakLkna.Top =
                     generateRandomTopPosition.Next(pnlFlakBatteryLkna.Top,
                     pnlFlakBatteryLkna.Top + pnlFlakBatteryLkna.Height - pbxFlakLkna.Height);

            }
            else
            {
                MessageBox.Show("reset the racer first");
            }
        }

        private void btnResetLkna_Click(object sender, EventArgs e)
        {
            ResetRacer();
            UpdateView();
        }

        void ResetRacer()
        {
            // Reset other racer-related variables if needed
/*            racerResseted = true;
            racerFinished = false;
            racerStarted = false;
            racerTime = 0;*/

            // Set the racer position to the initial horizontal position (15)
            racerPosition = 15;

            // Set the racer position using current racerPosition for horizontal 
            // and random vertical position
            pbxRacerLkna.Left = racerPosition;
            Random random = new Random();
            int randomTop = random.Next(pnlFlakBatteryLkna.Top, pnlFlakBatteryLkna.Bottom - pbxRacerLkna.Height);
            pbxRacerLkna.Top = randomTop;

            UpdateView();
        }



        void UpdateView()
        {
            lblFinishedLkna.Text = racerFinished.ToString();
            lblPositionLkna.Text = racerPosition.ToString();
            lblTimeLkna.Text = racerTime.ToString();

            pbxRacerLkna.Left = racerPosition;

            test.Text = Convert.ToString(pbxRacerLkna.Left);
            label8.Text = Convert.ToString(racerPosition);
        }

        private void tmrMain_Tick(object sender, EventArgs e)
        {
            try
            {
                if (trbMainIntervalLkna.IsHandleCreated)
                {
                    tmrMain.Interval = trbMainIntervalLkna.Value;
                }

                if (racerStarted)
                {
                    racerPosition = racerPosition + speedUpSteps;
                    racerTime++;

                    if (racerPosition > pnlFinishLineLkna.Left + 5)
                    {
                        racerFinished = true;
                        racerResseted = false;
                        tmrMain.Enabled = false;
                    }

                    if (cbxSpeedUpLkna.Checked)
                    {
                        Refresh();
                    }

                    UpdateView();
                    HandleGameKeys();
                    CollisionDetector();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error");
            }

            ToggleTimerMonitor();
        }
        private void CollisionDetector()
        {
            // Check if the racer's bounds intersect with the flak's bounds
            if (pbxRacerLkna.Bounds.IntersectsWith(pnlCroshairLkna.Bounds))
            {
                ResetRacer();
                pnlCroshairLkna.BackColor = Color.White;
            }
        }

        private void ToggleTimerMonitor()
        {
            if (pnlTimerMainMonitorLkna.BackColor == Color.Orange)
            {
                pnlTimerMainMonitorLkna.BackColor = Color.Yellow;
            }
            else
            {
                pnlTimerMainMonitorLkna.BackColor = Color.Orange;
            }
        }


        private void HandleGameKeys()
        {
            MoveFlak();
        }

        private void MoveFlak()
        {


            string m_shift = "";

            if (Control.ModifierKeys == Keys.Shift)
            {
                m_shift = "SHIFT";
            }

            switch (pressedKey)
            {
                case "W":
                    if (flakVertPosition > pnlFlakBatteryLkna.Top)
                    {
                        if (m_shift == "SHIFT")
                        {
                            flakVertPosition = flakVertPosition - 3;
                        }
                        else
                        {
                            flakVertPosition--;
                        }
                    }
                    break;

                case "A":
                    if (flakHorizPosition > pnlFlakBatteryLkna.Left + pnlFlakBatteryLkna.Width - 100)
                    {
                        flakHorizPosition--;
                    }
                    break;

                case "S":
                    if (flakVertPosition < (pnlFlakBatteryLkna.Top + pnlFlakBatteryLkna.Height - pbxFlakLkna.Height))
                    {
                        if (m_shift == "SHIFT")
                        {
                            flakVertPosition = flakVertPosition + 3;
                        }
                        else
                        {
                            flakVertPosition++;
                        }
                    }
                    break;

                case "D":
                    if (flakHorizPosition < pnlFlakBatteryLkna.Left - 20)
                    {
                        flakHorizPosition++;
                    }
                    break;

                case "X":
                    break;

                case "SHIFT":
                    break;
            }
            pbxFlakLkna.Top = flakVertPosition + 9;
            pbxFlakLkna.Left = flakHorizPosition;

            pnlCroshairLkna.Top = flakVertPosition + 9;

            lblXyPosFlakLkna.Text = flakHorizPosition.ToString() + "," + flakVertPosition.ToString();
            lblLockOnTargetLkna.Text = lockOnTargetDetector().ToString();
        }

        private bool lockOnTargetDetector()
        {
            bool lockOnTarget = false;

            if (pbxRacerLkna.Top >= pbxFlakLkna.Top && pbxRacerLkna.Top <= pbxFlakLkna.Top + pbxRacerLkna.Height)
            {
                lockOnTarget = true;
            }
            return lockOnTarget;
        }

        private void cbxSpeedUpLkna_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxSpeedUpLkna.Checked == true)
            {
                cbxSpeedUpLkna.Enabled = true;
                speedUpSteps = Convert.ToInt32(numSpeedUpLkna.Value);
            }
            else
            {
                numSpeedUpLkna.Enabled = false;
                speedUpSteps = 1;
            }
        }

        private void trbMainIntervalLkna_Scroll(object sender, EventArgs e)
        {
            tmrMain.Interval = trbMainIntervalLkna.Value;
            trbMainIntervalLkna.Text = trbMainIntervalLkna.Value.ToString();
        }

        private void numSpeedUpLkna_ValueChanged(object sender, EventArgs e)
        {
            if (cbxSpeedUpLkna.Checked == true)
            {
                speedUpSteps = Convert.ToInt32(numSpeedUpLkna.Value);
            }
        }

        private void btnStartTimerLkna_Click(object sender, EventArgs e)
        {
            tmrMain.Enabled = true;
            // Call MoveFlak if the racer has started moving
            if (racerStarted)
            {
                MoveFlak();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            pressedKey = e.KeyCode.ToString();
            lblActiveKeyLkna.Text = pressedKey;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            pressedKey = "";
            lblActiveKeyLkna.Text = pressedKey;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
