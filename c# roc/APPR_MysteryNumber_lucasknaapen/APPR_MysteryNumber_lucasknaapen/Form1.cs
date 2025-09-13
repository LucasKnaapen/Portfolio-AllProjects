using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace APPR_MysteryNumber_lucasknaapen
{
    public partial class Form1 : Form
    {
        //declare all variable
        Random genarateRandomValue = new Random();
        int valueStartAt = 0;
        int ValueStopAt = 0;
        int ValueRandom = 0;
        int m_selectIndex = 0;
        int ValueAttempts = 0;
        int WrongAttemptslkna = 0;
        int left = 0;
        int MaxTrackbar = 0;
        int ValueGues = 0;
        int GamesPlayed = 1;
        int MaxPrbAttemptsLkna = 0;
        int ProcentAttemptsLkna = 0;
        int MaxPrbWrongLkna = 0;
        int ProcentWrongLkna = 0;

        string Yourname = "";



        //a function for playing audio
        [DllImport("winmm.dll")]

        private static extern int mciSendString(string strCommand, StringBuilder strReturn, int iReturnLength, IntPtr hwndCallback);
        bool audioIsGestopt; public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            //tittle
            this.Text = "Lucas Knaapen";

            //methods for playing Airhorn audio
            StopAudio();
            Airhorn();

            //making properties visible an invisible
            pbxMysterynumberLkna.Visible = true;
            pbxLostLkna.Visible = false;
            btnAgainLkna.Visible = false;
            gbxInformationLkna.Visible = false;
            gbxPlayLkna.Visible = false;
            gbxSetupLkna.Visible = false;
            pbxWonLkna.Visible = false;

            //size of the form
            Size = new Size(275, 450);

            //location of the button
            btnAgainLkna.Location = new Point(198, 251);

            //with this you can't write in the combobox
            cbxAttemptsLkna.DropDownStyle = ComboBoxStyle.DropDownList;

            //background color of the form
            this.BackColor = Color.LightBlue;

            //showing value of GamesPlayed in a label
            lblGamesPlayedLkna.Text = GamesPlayed.ToString();
        }
        private void txbStartAtLkna_KeyPress(object sender, KeyPressEventArgs e)
        {
            //this allow only numbers and backspace
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txbStopAtLkna_KeyPress(object sender, KeyPressEventArgs e)
        {
            //this allow only numbers and backspace
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txbMyGuesLkna_KeyPress(object sender, KeyPressEventArgs e)
        {
            //this allow only numbers and backspace
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void btnStartLkna_Click(object sender, EventArgs e)
        {
            //if textbox is empty or if it says "youre name" show a messagebox
            if (string.IsNullOrEmpty(txbYourNameLkna.Text) || txbYourNameLkna.Text.Trim().ToLower() == "youre name")
            {
                MessageBox.Show("fill in your name");
                return;
            }


            //new size of the form
            Size = new Size(300, 650);

            //makes groupboxes visible and invisible
            gbxInformationLkna.Visible = true;
            gbxStartLkna.Visible = false;
            gbxPlayLkna.Visible = true;
            gbxSetupLkna.Visible = true;

            //disabled gbxPlayLkna
            gbxPlayLkna.Enabled = false;
            
            //locations of the groupboxes
            gbxSetupLkna.Location = new Point(12, 12);
            gbxPlayLkna.Location = new Point(12, 175);
            gbxInformationLkna.Location = new Point(12, 377);

            //calling scroll method
            scroll();
            //show text in the richtextbox
            rtbInformationLkna.AppendText("the game strarted" + "\n");

            //showing value of Yourname in a label
            Yourname = Convert.ToString(txbYourNameLkna.Text);
        }


        private void btnGoLkna_Click(object sender, EventArgs e)
        {
            if (int.Parse(txbStopAtLkna.Text) < int.Parse(txbStartAtLkna.Text))
            {
                // Check if ValueStopAt is greater than ValueStartAt
                MessageBox.Show("ValueStopAt cannot be greater than ValueStartAt");
                return;
            }

            //if the textboxes are empty show a messagebox
            if (string.IsNullOrEmpty(txbStartAtLkna.Text) || string.IsNullOrEmpty(txbStopAtLkna.Text) || string.IsNullOrEmpty(cbxAttemptsLkna.Text))
            {
                MessageBox.Show("fill in all values");
                return;
            }
            else //if the textboxes are not empty then do this
            {
                //enable and disable groupboxes
                gbxPlayLkna.Enabled = true;
                gbxSetupLkna.Enabled = false;

                //showing value of ValueStartAt and ValueStopAt in a label
                valueStartAt = Convert.ToInt32(txbStartAtLkna.Text);
                ValueStopAt = Convert.ToInt32(txbStopAtLkna.Text);

                //genarate a random number between ValueStartAt and ValueStopAt
                ValueRandom = genarateRandomValue.Next(valueStartAt, ValueStopAt);

                //calling scroll method
                scroll();
                //show the text in richtextbox
                rtbInformationLkna.AppendText("guess the random number" + "\n");

            }
        }

        private void btnGuesLkna_Click(object sender, EventArgs e)
        {
            //validate if the input is a valid number
            if (int.TryParse(txbMyGuesLkna.Text, out int ValidGues))
            {
                //check if the guesses between ValueStartAt and ValueStopAt
                if (ValidGues < valueStartAt || ValidGues > ValueStopAt)
                {
                    MessageBox.Show($"Please enter a number between {valueStartAt} and {ValueStopAt}.");
                    return;
                }

                ValueGues = ValidGues;
            }

            
            WrongAttemptslkna++;//increasing WrongAttempts
            ValueAttempts--;//dicreasing ValueAttempts

            //update progresbar if there is any attempts left
            if (left != 0)
            {
                // calculate procent of the progresbar
                MaxPrbAttemptsLkna = 100 / left * (ValueAttempts);
                ProcentAttemptsLkna = MaxPrbAttemptsLkna;
                // Prevent values below the progress bar's minimum.
                pgbAttemptsLkna.Value = Math.Max(pgbAttemptsLkna.Minimum, Math.Min(pgbAttemptsLkna.Maximum, ProcentAttemptsLkna));
            }
            else
            {
                // If no attempts left, set progress bar to zero
                MaxPrbAttemptsLkna = 0;
                // Prevent values above the progress bar's maximum.
                ProcentAttemptsLkna = MaxPrbAttemptsLkna;
                pgbAttemptsLkna.Value = Math.Max(pgbAttemptsLkna.Minimum, Math.Min(pgbAttemptsLkna.Maximum, ProcentAttemptsLkna));
            }


            //update progresbar if there is any attempts left
            if (left != 0)
            {
                // calculate procent of the progresbar
                MaxPrbWrongLkna = 100 / left * (WrongAttemptslkna);
                ProcentWrongLkna = MaxPrbWrongLkna;
                // Prevent values below the progress bar's minimum.
                pgbWrongLkna.Value = Math.Max(pgbWrongLkna.Minimum, Math.Min(pgbWrongLkna.Maximum, ProcentWrongLkna));
            }
            else
            {
                // If no attempts left, set progress bar to zero
                MaxPrbWrongLkna = 0;
                // Prevent values above the progress bar's maximum.
                ProcentWrongLkna = MaxPrbWrongLkna;
                pgbWrongLkna.Value = Math.Max(pgbWrongLkna.Minimum, Math.Min(pgbWrongLkna.Maximum, ProcentWrongLkna));
            }

            //check if there is any attempts left
            if (ValueAttempts == 0)
            {
                //send picture to background
                pbxLostLkna.SendToBack();

                //change the visibility of groupboxes
                gbxInformationLkna.Visible = false;
                gbxPlayLkna.Visible = false;
                gbxSetupLkna.Visible = false;
                pbxLostLkna.Visible = true;
                btnAgainLkna.Visible = true;

                //new form size
                Size = new Size(550, 370);

                //new location and size of the picturebox
                pbxLostLkna.Location = new Point(0, 0);
                pbxLostLkna.Size = new Size(483, 303);

                //show messagebox
                MessageBox.Show("you didnt win " + Yourname);
            }

            //showing value of left and wrong in a label
            lblLeftLkna.Text = ValueAttempts.ToString();
            lblWrongLkna.Text = WrongAttemptslkna.ToString();

            // Set the maximum value for the TrackBar
            MaxTrackbar = ValueRandom;
            trbHotColdLkna.Maximum = ValueRandom;

            // Check if ValueGues equals the maximum value
            if (ValueGues == trbHotColdLkna.Maximum)
            {
                //play audio
                StopAudio();
                Temple();
                //sets to the max of trackbar 
                trbHotColdLkna.Value = trbHotColdLkna.Maximum;
            }
            else if (ValueGues > trbHotColdLkna.Maximum)
            {
                //play audio moof
                StopAudio();
                Moof();

                // Adjust the value of the trackbar to see when the user's guess comes close the maximum value
                trbHotColdLkna.Value = trbHotColdLkna.Maximum - (ValueGues - trbHotColdLkna.Maximum);

                //calling scroll method
                scroll();
                //show the text with different color in richtextbox
                rtbInformationLkna.SelectionColor = Color.Red;
                rtbInformationLkna.AppendText("wrong" + "\n");

                //change backgroundcolor
                this.BackColor = Color.Red;

            }
            else
            {
                //play audio moof
                StopAudio();
                Moof();

                // Set the value of the trackbar to match the user's guess
                trbHotColdLkna.Value = ValueGues;

                //calling scroll method
                scroll();
                //show the text with different color in richtextbox
                rtbInformationLkna.SelectionColor = Color.Red;
                rtbInformationLkna.AppendText("wrong" + "\n");

                //change backcolor
                this.BackColor = Color.Red;
            }

            // Check if ValueGues equals the ValueRandom
            if (Convert.ToInt32(txbMyGuesLkna.Text) == ValueRandom)
            {
                //change the visibility of groupboxes
                gbxInformationLkna.Visible = false;
                gbxPlayLkna.Visible = false;
                gbxSetupLkna.Visible = false;
                pbxWonLkna.Visible = true;
                btnAgainLkna.Visible = true;

                //new size of form
                Size = new Size(550, 370);

                //new location and size of the picturebox
                pbxWonLkna.Size = new Size(471, 291);
                pbxWonLkna.Location = new Point(12, 12);

                //change backgroundcolor
                this.BackColor = Color.Green;

                //show messagebox
                MessageBox.Show("you won " + Yourname + "\n" + "this game is created by lucas knaapen");
            }
        }

        private void cbxAttemptsLkna_SelectedIndexChanged(object sender, EventArgs e)
        {
            attemptsSelectIndex();
        }


        private void attemptsSelectIndex()
        {
            // Get the selected index from the attempts combo box
            m_selectIndex = cbxAttemptsLkna.SelectedIndex;

            switch (m_selectIndex)
            {
                //you choose how many attempt you want
                case 0:
                    ValueAttempts = 5;
                    left = 5;
                    break;
                case 1:
                    ValueAttempts = 15;
                    left = 15;
                    break;
                case 2:
                    ValueAttempts = 25;
                    left = 25;
                    break;
                case 3:
                    ValueAttempts = 50;
                    left = 50;
                    break;
                case 4:
                    ValueAttempts = 75;
                    left = 75;
                    break;
            }
        }

        
        private void btnCheatLkna_Click(object sender, EventArgs e)
        {
            //calling scroll method
            scroll();
            //show the text in richtextbox
            rtbInformationLkna.AppendText("random value is " + ValueRandom + "\n");
        }

        private void btnLocateLkna_Click(object sender, EventArgs e)
        {
            //calling scroll method
            scroll();
            //show the text in richtextbox
            rtbInformationLkna.AppendText(Application.StartupPath + "\n");
        }

        private void btnClearLkna_Click(object sender, EventArgs e)
        {
            //calling scroll method
            scroll();
            //show the text in richtextbox
            rtbInformationLkna.Clear();
        }
        private void btnAboutLkna_Click(object sender, EventArgs e)
        {
            //calling scroll method
            scroll();
            //show the text in richtextbox
            rtbInformationLkna.AppendText("in this game you need to gues what the random number is" + "\n");
        }


        private void scroll()
        {
            //scrolls the richtextbox down to the caret position
            rtbInformationLkna.ScrollToCaret();
        }

        private void Temple()
        {
            if (cbxMuteLkna.Checked == false)
            {
                // Set the file location for the 'Temple' audio
                string m_location;
                m_location = Application.StartupPath;
                m_location = m_location + "\\..\\..\\snd\\Temple.aiff";
                // Open and play the audio file 
                mciSendString("open \"" + m_location + "\" type mpegvideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = false;
            }
        }

        private void Moof()
        {
            if (cbxMuteLkna.Checked == false)
            {
                // Set the file location for the 'moof' audio
                string m_location;
                m_location = Application.StartupPath;
                m_location = m_location + "\\..\\..\\snd\\moof.aiff";
                // Open and play the audio file 
                mciSendString("open \"" + m_location + "\" type mpegvideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = false;
            }
        }

        private void Airhorn()
        {
                // Set the file location for the 'Airhorn' audio
                string m_location;
                m_location = Application.StartupPath;
                m_location = m_location + "\\..\\..\\snd\\airhorn-6466.mp3";
                // Open and play the audio file 
                mciSendString("open \"" + m_location + "\" type mpegvideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = false;

        }

        private void StopAudio()
        {
            if (cbxMuteLkna.Checked == false)
            {
                //close media file
                mciSendString("close MediaFile", null, 0, IntPtr.Zero);

                audioIsGestopt = false;
            }
        }
        private void btnAgainLkna_Click(object sender, EventArgs e)
        {
                //resets all values
                valueStartAt = 0;
                ValueStopAt = 0;
                ValueRandom = 0;
                ValueAttempts = 0;
                WrongAttemptslkna = 0;
                left = 0;
                MaxTrackbar = 0;
                ValueGues = 0;

                MaxPrbAttemptsLkna = 0;
                ProcentAttemptsLkna = 0;
                MaxPrbWrongLkna = 0;
                ProcentWrongLkna = 0;

                pgbAttemptsLkna.Value = 0;
                pgbWrongLkna.Value = 0;
                trbHotColdLkna.Value = 0;

                //change the visibility of groupboxes
                pbxLostLkna.Visible = false;
                pbxWonLkna.Visible = false;
                btnAgainLkna.Visible = false;
                gbxInformationLkna.Visible = false;
                gbxPlayLkna.Visible = false;
                gbxSetupLkna.Visible = false;
                gbxStartLkna.Visible = true;

                // Reset the combobox
                cbxAttemptsLkna.SelectedIndex = -1;

                //change background color
                this.BackColor = Color.LightBlue;

                //new form size
                Size = new Size(275, 450);
                // Enable and disable goupboxes

                gbxSetupLkna.Enabled = true;
                gbxPlayLkna.Enabled = false;
                txbStartAtLkna.Enabled = true;
                txbStopAtLkna.Enabled = true;
                cbxAttemptsLkna.Enabled = true;

                // Clear textboxes
                txbStartAtLkna.Text = string.Empty;
                txbStopAtLkna.Text = string.Empty;
                txbMyGuesLkna.Text = string.Empty;

                //clear labels
                lblLeftLkna.Text = "--";
                lblWrongLkna.Text = "--";

                //increase gamesplayed
                GamesPlayed++;

                //showing value of gameplayed in a label
                lblGamesPlayedLkna.Text = GamesPlayed.ToString();

                //Reset the textbox to youre name
                txbYourNameLkna.Text = "youre name";
        }


        private void btnTestRndLkna_Click(object sender, EventArgs e)
        {
            //disable textboxes and combobox
            txbStartAtLkna.Enabled = false;
            txbStopAtLkna.Enabled = false;
            cbxAttemptsLkna.Enabled = false;
            gbxPlayLkna.Enabled = true;
            gbxSetupLkna.Enabled = false;

            //set values for testing
            valueStartAt = 5;
            ValueStopAt = 10;
            ValueAttempts = 15;
            left = 15;

            //show values in the textboxes
            txbStartAtLkna.Text = valueStartAt.ToString();
            txbStopAtLkna.Text = ValueStopAt.ToString();

            //show value in the combobox
            cbxAttemptsLkna.Items.Add(ValueAttempts);
            cbxAttemptsLkna.SelectedItem = ValueAttempts;

            //genarate a random number between ValueStartAt and ValueStopAt
            ValueRandom = genarateRandomValue.Next(valueStartAt, ValueStopAt);

            rtbInformationLkna.Clear();
            //calling scroll method
            scroll();
            //show the text in richtextbox
            rtbInformationLkna.AppendText("guess the random number" + "\n");
        }


        private void txbYourNameLkna_Enter(object sender, EventArgs e)
        {
            // Change the text in the 'Your Name' textbox
            txbYourNameLkna.Text = "";
        }
    }
}
