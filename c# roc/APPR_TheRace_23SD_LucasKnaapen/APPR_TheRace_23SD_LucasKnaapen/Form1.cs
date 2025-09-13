using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace APPR_TheRace_23SD_LucasKnaapen
{
    public partial class Form1 : Form
    {
        int finishOrder = 0;
        int tickSpeed = 10;
        int finishedRacersCount = 0;
        int elapsedTime = 0;

        const int targetXPos = 20;

        Race obRacerOne = new Race();
        Race obRacerTwo = new Race();
        Race obRacerThree = new Race();
        Race obRacerFour = new Race();

        // Initialize file dialogs for saving and opening files
        SaveFileDialog diaFileSave = new SaveFileDialog();
        OpenFileDialog diaFileOpen = new OpenFileDialog();

        string relativeFileDirectory = "";
        string storedFileName = "";

        int totalFinishOrder = 0;
        int orderFinished = 0;

        int xFromPos2;
        int yFromPos2;
        int xToPos2;
        int yToPos2;

        int yToPos3;
        int xToPos3;
        int xFromPos3;
        int yFromPos3;

        int yToPos4;
        int xToPos4;
        int xFromPos4;
        int yFromPos4;

        int xToPos;
        int yToPos;
        int xFromPos;
        int yFromPos;

        private int initialXPosition = 20;

        private const int minDifference = 200;

        Random CreateRandomValue = new Random();

        System.Drawing.Pen DrawingPen = new System.Drawing.Pen(System.Drawing.Color.DarkBlue, 1f);
        System.Drawing.Pen DrawingPen1 = new System.Drawing.Pen(System.Drawing.Color.Red, 1f);
        System.Drawing.Pen DrawingPen2 = new System.Drawing.Pen(System.Drawing.Color.Green, 1f);
        System.Drawing.Pen DrawingPen3 = new System.Drawing.Pen(System.Drawing.Color.Orange, 1f);


        System.Drawing.Graphics formGraphics;

        // List to hold stretchable picture boxes
        List<PictureBox> stretchPictureBoxes;

        public Form1()
        {
            InitializeComponent();

            // Initialize the stretchPictureBoxes list
            stretchPictureBoxes = new List<PictureBox>
            {
                pbxStretch1Lkna,
                pbxStretch2Lkna,
                pbxStretch3Lkna,
                pbxStretch4Lkna
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DateTime currentDate = DateTime.Today;
            MessageBox.Show("my name is lucas knaapen and Today's date is: " + currentDate.ToShortDateString());
            //tab control appearance
            tbcMainLkna.Appearance = TabAppearance.FlatButtons;
            tbcMainLkna.ItemSize = new Size(0, 1);
            tbcMainLkna.SizeMode = TabSizeMode.Fixed;

            // Set interval for race timer and update label
            tmrRaceLkna.Interval = tickSpeed;
            lblspeedTickLkna.Text = "Tick Speed: " + tickSpeed + " ms";

            pnlCanvasLkna.BackColor = Color.White;

            // Set relative file directory for saving/loading
            relativeFileDirectory = Application.StartupPath + "\\..\\..\\doc\\";

            // Set the minimum and maximum values for the trackbar
            trackBar.Minimum = 500;
            trackBar.Maximum = 1600;

            // Set the initial values for the text boxes
            txbMinSpeedLkna.Text = trackBar.Minimum.ToString();
            txbMaxSpeedLkna.Text = (trackBar.Minimum + minDifference).ToString();

            // Add event handler for value change
            trackBar.ValueChanged += TrackBar_ValueChanged;

            this.Size = new Size(950, 500);
            btnRaceLkna.Enabled = false;

            InitGraph();
            InitGlobals();
        }

        private async void btnRaceLkna_Click(object sender, EventArgs e)
        {
            foreach (var pictureBox in stretchPictureBoxes)
            {
                pictureBox.Width = 18;
                pictureBox.Left = 24;
                pictureBox.Visible = true;
            }
            obRacerOne.resetPosition(20);
            obRacerTwo.resetPosition(20);
            obRacerThree.resetPosition(20);
            obRacerFour.resetPosition(20);

            // Enable the race timer
            tmrRaceLkna.Enabled = true;

            // Set racer speeds based on text box inputs
            SetRacerSpeedsFromTextBoxes();

            // Update positions and speed labels for each racer
            UpdateRacer(obRacerOne, pbxRacer1Lkna, lblRacer1Lkna);
            UpdateRacer(obRacerTwo, pbxRacer2Lkna, lblRacer2Lkna);
            UpdateRacer(obRacerThree, pbxRacer3Lkna, lblRacer3Lkna);
            UpdateRacer(obRacerFour, pbxRacer4Lkna, lblRacer4Lkna);

            finishOrder = 1;
            // Initialize racer finish status
            obRacerOne.racerFinished = false;
            obRacerTwo.racerFinished = false;
            obRacerThree.racerFinished = false;
            obRacerFour.racerFinished = false;


            // Infinite loop to repeat the race
            while (!obRacerOne.racerFinished && !obRacerTwo.racerFinished && !obRacerThree.racerFinished && !obRacerFour.racerFinished)
            {
                // If checkbox for static speed is checked, exit the loop
                if (cbxStaticSpeedLkna.Checked)
                {
                    break;
                }
                await DelayAsync(2000);

                SetRacerSpeedsFromTextBoxes();
                ViewRaceSpeed();

                finishedRacersCount = 0;
                elapsedTime = 0;
            }
        }

        // delay method
        private async Task DelayAsync(int milliseconds)
        {
            await Task.Delay(milliseconds);
        }

        // Method to set racer speeds based on text box inputs
        private void SetRacerSpeedsFromTextBoxes()
        {
            int minSpeed = Convert.ToInt32(txbMinSpeedLkna.Text);
            int maxSpeed = Convert.ToInt32(txbMaxSpeedLkna.Text);

            obRacerOne.setSpeed(minSpeed, maxSpeed);
            obRacerTwo.setSpeed(minSpeed, maxSpeed);
            obRacerThree.setSpeed(minSpeed, maxSpeed);
            obRacerFour.setSpeed(minSpeed, maxSpeed);

            obRacerOne.calculateStepSize(pnlFinishLkna.Left);
            obRacerTwo.calculateStepSize(pnlFinishLkna.Left);
            obRacerThree.calculateStepSize(pnlFinishLkna.Left);
            obRacerFour.calculateStepSize(pnlFinishLkna.Left);
        }

        // Method to update racer position and check if racer finished
        private void UpdateRacer(Race racer, PictureBox pictureBox, Label finishLabel)
        {
            if (!racer.racerFinished)
            {
                racer.calculateCurrentPosition();
                pictureBox.Left = racer.GetActualPositionInLaneRounded;

                if (pictureBox.Left > pnlFinishLkna.Left)
                {
                    pictureBox.Left = pnlFinishLkna.Left;
                }

                UpdateStretchPictureBoxWidth(obRacerOne, 1, stretchPictureBoxes);
                UpdateStretchPictureBoxWidth(obRacerTwo, 2, stretchPictureBoxes);
                UpdateStretchPictureBoxWidth(obRacerThree, 3, stretchPictureBoxes);
                UpdateStretchPictureBoxWidth(obRacerFour, 4, stretchPictureBoxes);

                CheckFinishLine(racer, pictureBox, finishLabel);
            }
        }

        // Method to update stretchable picture box width based on racer
        private void UpdateStretchPictureBoxWidth(Race racer, int racerIndex, List<PictureBox> stretchPictureBoxes)
        {
            if (!racer.racerFinished)
            {
                int racerWidth = racer.GetActualPositionInLaneRounded - pnlCanvasLkna.Left;

                // Check if the racer has moved at least 100 pixels
                if (racerWidth > 100)
                {
                    int maxWidth = 300; // Maximum width for the stretchable picture box

                    switch (racerIndex)
                    {
                        case 1:
                            // Calculate the new width ensuring it doesn't exceed the maximum width
                            int newWidth1 = Math.Min(maxWidth, racerWidth);
                            // Set the width of the stretchable picture box
                            stretchPictureBoxes[0].Width = newWidth1;
                            // Set the left position of the stretchable picture box
                            stretchPictureBoxes[0].Left = racer.GetActualPositionInLaneRounded - newWidth1;
                            break;
                        case 2:
                            int newWidth2 = Math.Min(maxWidth, racerWidth);
                            stretchPictureBoxes[1].Width = newWidth2;
                            stretchPictureBoxes[1].Left = racer.GetActualPositionInLaneRounded - newWidth2;
                            break;
                        case 3:
                            int newWidth3 = Math.Min(maxWidth, racerWidth);
                            stretchPictureBoxes[2].Width = newWidth3;
                            stretchPictureBoxes[2].Left = racer.GetActualPositionInLaneRounded - newWidth3;
                            break;
                        case 4:
                            int newWidth4 = Math.Min(maxWidth, racerWidth);
                            stretchPictureBoxes[3].Width = newWidth4;
                            stretchPictureBoxes[3].Left = racer.GetActualPositionInLaneRounded - newWidth4;
                            break;
                        default:
                            break;
                    }
                }
            }
        }


        private void tmrRaceLkna_Tick(object sender, EventArgs e)
        {
            // Scale factor for graph
            int scaleFactor = 60;

            // Update position and check finish line for each racer
            UpdateRacer(obRacerOne, pbxRacer1Lkna, lblRacer1Lkna);
            CheckFinishLine(obRacerOne, pbxRacer1Lkna, lblRacer1Lkna);

            UpdateRacer(obRacerTwo, pbxRacer2Lkna, lblRacer2Lkna);
            CheckFinishLine(obRacerTwo, pbxRacer2Lkna, lblRacer2Lkna);

            UpdateRacer(obRacerThree, pbxRacer3Lkna, lblRacer3Lkna);
            CheckFinishLine(obRacerThree, pbxRacer3Lkna, lblRacer3Lkna);

            UpdateRacer(obRacerFour, pbxRacer4Lkna, lblRacer4Lkna);
            CheckFinishLine(obRacerFour, pbxRacer4Lkna, lblRacer4Lkna);

            // Draw graph
            DrawGraphHorizontally(obRacerOne.GetStepSizePerTick * scaleFactor, 1);
            DrawGraphHorizontally(obRacerTwo.GetStepSizePerTick * scaleFactor, 2);
            DrawGraphHorizontally(obRacerThree.GetStepSizePerTick * scaleFactor, 3);
            DrawGraphHorizontally(obRacerFour.GetStepSizePerTick * scaleFactor, 4);

            // Stop timer if all racers finished
            if (obRacerOne.racerFinished && obRacerTwo.racerFinished && obRacerThree.racerFinished && obRacerFour.racerFinished)
            {
                tmrRaceLkna.Enabled = false;
                return;
            }

            /*UpdateTickSpeedLabel();*/
        }

        /*Method to update tick speed label based on elapsed time
        this works but then the pictures are slowed down if you want to check just uncomment UpdateTickSpeedLabel*/
        private void UpdateTickSpeedLabel()
        {
            elapsedTime += tickSpeed;

            if (elapsedTime <= 1000)
            {
                tickSpeed += 10;
                if (tickSpeed < 10)
                    tickSpeed = 10;

                tmrRaceLkna.Interval = tickSpeed;

                lblspeedTickLkna.Text = "Tick Speed: " + tickSpeed + " ms";

                elapsedTime = 0;
            }
        }

        // Method to check if a racer has crossed the finish line
        private void CheckFinishLine(Race racer, PictureBox pictureBox, Label finishLabel)
        {
            // Check if the racer's PictureBox has reached or passed the finish line
            if (pictureBox.Right >= pnlFinishLkna.Left && !racer.racerFinished)
            {
                // Mark the racer as finished
                racer.racerFinished = true;

                // Update the finish label to display the racer's finish order
                finishLabel.Text = "Finish Order: " + finishOrder++;

                // Determine which racer finished and log their finish order
                switch (finishLabel.Name)
                {
                    case "lblRacer1Lkna":
                        LogFinishOrder("Racer 1", finishOrder - 1);
                        break;
                    case "lblRacer2Lkna":
                        LogFinishOrder("Racer 2", finishOrder - 1);
                        break;
                    case "lblRacer3Lkna":
                        LogFinishOrder("Racer 3", finishOrder - 1);
                        break;
                    case "lblRacer4Lkna":
                        LogFinishOrder("Racer 4", finishOrder - 1);
                        break;
                }

                // Update the total finish order and the count of finished racers
                totalFinishOrder = finishOrder + 1;
                orderFinished = finishOrder + 1;
                finishedRacersCount++;
                totalFinishOrder++;

                // Hide the stretchable picture box associated with the finished racer
                switch (finishLabel.Name)
                {
                    case "lblRacer1Lkna":
                        stretchPictureBoxes[0].Visible = false;
                        break;
                    case "lblRacer2Lkna":
                        stretchPictureBoxes[1].Visible = false;
                        break;
                    case "lblRacer3Lkna":
                        stretchPictureBoxes[2].Visible = false;
                        break;
                    case "lblRacer4Lkna":
                        stretchPictureBoxes[3].Visible = false;
                        break;
                }

                // Check if all racers have finished, and stop the timer if so
                if (finishedRacersCount == 4)
                {
                    tmrRaceLkna.Enabled = false;
                }
            }
        }


        //default speed
        private void btnDefaultLkna_Click(object sender, EventArgs e)
        {
            txbMinSpeedLkna.Text = "600";
            txbMaxSpeedLkna.Text = "800";
        }

        //set speed of the texboxes
        private void btnSetLkna_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txbMinSpeedLkna.Text) || string.IsNullOrEmpty(txbMaxSpeedLkna.Text))
            {
                MessageBox.Show("Please fill in both minimum and maximum speeds before starting the race.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnRaceLkna.Enabled = true;

            int n_minSpeed = Convert.ToInt32(txbMinSpeedLkna.Text);
            int n_maxSpeed = Convert.ToInt32(txbMaxSpeedLkna.Text);

            // Set custom speeds for all racers

            SetRacerSpeeds(n_minSpeed, n_maxSpeed);
            ViewRaceSpeed();

            obRacerOne.racerName = "plane 1";
            obRacerTwo.racerName = "plane 2";
            obRacerThree.racerName = "plane 3";
            obRacerFour.racerName = "plane 4";

            showNames();
            nameChangelkna();
        }

        // Sets custom speeds for all racers and calculates step sizes based on the finish line position.
        private void SetRacerSpeeds(int minSpeed, int maxSpeed)
        {
            // Set custom speeds for each racer
            obRacerOne.setSpeed(minSpeed, maxSpeed);
            obRacerTwo.setSpeed(minSpeed, maxSpeed);
            obRacerThree.setSpeed(minSpeed, maxSpeed);
            obRacerFour.setSpeed(minSpeed, maxSpeed);

            // Calculate step sizes for each racer based on the position of the finish line
            obRacerOne.calculateStepSize(pnlFinishLkna.Left);
            obRacerTwo.calculateStepSize(pnlFinishLkna.Left);
            obRacerThree.calculateStepSize(pnlFinishLkna.Left);
            obRacerFour.calculateStepSize(pnlFinishLkna.Left);
        }

        // Updates the displayed speeds of all racers.
        private void ViewRaceSpeed()
        {
            // Update labels with the current step sizes of each racer
            lblRacer1SpeedLkna.Text = obRacerOne.GetStepSizePerTick.ToString();
            lblRacer2SpeedLkna.Text = obRacerTwo.GetStepSizePerTick.ToString();
            lblRacer3SpeedLkna.Text = obRacerThree.GetStepSizePerTick.ToString();
            lblRacer4SpeedLkna.Text = obRacerFour.GetStepSizePerTick.ToString();
        }

        // Initializes the graph for displaying racer progress.
        private void InitGraph()
        {
            // Create graphics object for the canvas panel
            formGraphics = pnlCanvasLkna.CreateGraphics();

            // Set pen widths for different racer lines
            DrawingPen.Width = 1;
            DrawingPen1.Width = 1;
            DrawingPen2.Width = 1;
            DrawingPen3.Width = 1;
        }

        // Initializes global variables for graphical positions.
        private void InitGlobals()
        {
            // Initialize positions for racers 2, 3, and 4
            xFromPos2 = xToPos2 = xToPos3 = xToPos4 = pnlCanvasLkna.Left;
            yFromPos2 = yToPos2 = yToPos3 = yToPos4 = pnlCanvasLkna.Height;
        }

        // Draws the progress graph for a racer horizontally.
        private void DrawGraphHorizontally(double racerSpeed, int racerIndex)
        {
            // Determine which racer's progress to draw based on the index
            switch (racerIndex)
            {
                case 1:
                    // Update position and draw progress for racer 1
                    yToPos = Convert.ToInt32(racerSpeed);
                    xToPos++;
                    formGraphics.DrawLine(DrawingPen, xFromPos, yFromPos, xToPos, yToPos);
                    xFromPos = xToPos;
                    yFromPos = yToPos;
                    break;
                case 2:
                    // Update position and draw progress for racer 2
                    yToPos2 = Convert.ToInt32(racerSpeed);
                    xToPos2++;
                    formGraphics.DrawLine(DrawingPen1, xFromPos2, yFromPos2, xToPos2, yToPos2);
                    xFromPos2 = xToPos2;
                    yFromPos2 = yToPos2;
                    break;
                case 3:
                    // Update position and draw progress for racer 3
                    yToPos3 = Convert.ToInt32(racerSpeed);
                    xToPos3++;
                    formGraphics.DrawLine(DrawingPen2, xFromPos3, yFromPos3, xToPos3, yToPos3);
                    xFromPos3 = xToPos3;
                    yFromPos3 = yToPos3;
                    break;
                case 4:
                    // Update position and draw progress for racer 4
                    yToPos4 = Convert.ToInt32(racerSpeed);
                    xToPos4++;
                    formGraphics.DrawLine(DrawingPen3, xFromPos4, yFromPos4, xToPos4, yToPos4);
                    xFromPos4 = xToPos4;
                    yFromPos4 = yToPos4;
                    break;
                default:
                    break;
            }
        }

        private void btnResetLkna_Click(object sender, EventArgs e)
        {
            tmrRaceLkna.Enabled = false;

            // Reset the finish order
            finishOrder = 1;

            // Reset each racer's finish status
            obRacerOne.racerFinished = false;
            obRacerTwo.racerFinished = false;
            obRacerThree.racerFinished = false;
            obRacerFour.racerFinished = false;

            // Clear the finish labels
            lblRacer1Lkna.Text = "";
            lblRacer2Lkna.Text = "";
            lblRacer3Lkna.Text = "";
            lblRacer4Lkna.Text = "";

            // Reset the drawing positions
            xToPos = pnlCanvasLkna.Left;
            yToPos = pnlCanvasLkna.Height;
            xFromPos = pnlCanvasLkna.Left;
            yFromPos = pnlCanvasLkna.Height;

            xToPos2 = pnlCanvasLkna.Left;
            yToPos2 = pnlCanvasLkna.Height;
            xFromPos2 = pnlCanvasLkna.Left;
            yFromPos2 = pnlCanvasLkna.Height;

            xToPos3 = pnlCanvasLkna.Left;
            yToPos3 = pnlCanvasLkna.Height;
            xFromPos3 = pnlCanvasLkna.Left;
            yFromPos3 = pnlCanvasLkna.Height;

            xToPos4 = pnlCanvasLkna.Left;
            yToPos4 = pnlCanvasLkna.Height;
            xFromPos4 = pnlCanvasLkna.Left;
            yFromPos4 = pnlCanvasLkna.Height;

            // Reset the tick speed
            tickSpeed = 10;
            tmrRaceLkna.Interval = tickSpeed;
            lblspeedTickLkna.Text = "Tick Speed: " + tickSpeed + " ms";

            // Reset the race-related variables
            finishedRacersCount = 0;
            elapsedTime = 0;

            // Reset stretchable picture box widths
            foreach (var pictureBox in stretchPictureBoxes)
            {
                pictureBox.Width = 18; // Set width to 18 pixels
                pictureBox.Visible = true;
                pbxStretch1Lkna.Left = pbxRacer1Lkna.Left + 10;
                pbxStretch2Lkna.Left = pbxRacer2Lkna.Left + 10;
                pbxStretch3Lkna.Left = pbxRacer3Lkna.Left + 10;
                pbxStretch4Lkna.Left = pbxRacer4Lkna.Left + 10;
            }

            // Clear the graph
            formGraphics.Clear(Color.White);
            InitGlobals();

            // Start the reset animation timer
            tmrResetAnimation.Enabled = true;
        }

        // Displays information about the racing application.
        private void msiTheRaceAboutLkna_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This is a racing application created by Lucas Knaapen", "About",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Handles the event when the user attempts to quit the application.
        private void msiTheRaceQuitLkna_Click(object sender, EventArgs e)
        {
            //user confirm quitting the application
            if (DialogResult.Yes == MessageBox.Show("Do you want to close the application?", "Quit",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
            {
                Application.Exit();
            }
            else
            {
                // Inform the user that the application will continue running
                MessageBox.Show("Moving on..", "Second Thoughts", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        // Switches to the settings tab
        private void msiViewSettingsLkna_Click(object sender, EventArgs e)
        {
            tbcMainLkna.SelectedTab = tbpSettingsLkna;

            this.Size = new Size(1017, 568);
        }

        // Switches to the race tab
        private void msiViewTheRaceLkna_Click(object sender, EventArgs e)
        {
            tbcMainLkna.SelectedTab = tbpTheRaceLkna;
            this.Size = new Size(950, 550);
        }

        // Displays a message providing guidance on how to use the application.
        private void msiHelpLkna_Click(object sender, EventArgs e)
        {
            try
            {
                // Display a confirmation message box
                DialogResult result = MessageBox.Show("Do you want to open the manual?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // If the user confirms, open the PDF file
                if (result == DialogResult.Yes)
                {
                    string pdfFilePath = @"C:\troep\manual.pdf";

                    // Check if the file exists
                    if (System.IO.File.Exists(pdfFilePath))
                    {
                        // Open the PDF file using the default associated application
                        Process.Start(pdfFilePath);
                    }
                    else
                    {
                        MessageBox.Show("The specified PDF file does not exist.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Writes the current minimum and maximum speeds to a file.
        private void WriteFile()
        {
            // Open a StreamWriter to append data to the file
            using (StreamWriter settingsRecorder = new StreamWriter(relativeFileDirectory, true))
            {
                // Write the current speeds to the file
                settingsRecorder.WriteLine($"{txbMinSpeedLkna.Text},{txbMaxSpeedLkna.Text}");
            }
        }

        private void msiFileSaveResultsLkna_Click(object sender, EventArgs e)
        {
            diaFileSave.FileName = "speed.txt"; // default file name in the dialogbox
            diaFileSave.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (diaFileSave.ShowDialog() == DialogResult.OK)
            {
                relativeFileDirectory = diaFileSave.FileName; // save for later use
                rtbLoggingLkna.AppendText("Location and filename: " + relativeFileDirectory + "\n" + "\n");
                storedFileName = Path.GetFileName(relativeFileDirectory); // only file name
                rtbLoggingLkna.AppendText("Filename only: " + storedFileName + "\n");
                // append adds text to the existing file contents
                WriteFile();
            }
        }

        private void btnLoadSettingsLkna_Click(object sender, EventArgs e)
        {
            diaFileOpen.FileName = ""; // Clear any previously selected file
            diaFileOpen.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (diaFileOpen.ShowDialog() == DialogResult.OK)
            {
                string filename = diaFileOpen.FileName;

                // Read the settings from the selected file and update the text boxes
                try
                {
                    using (StreamReader reader = new StreamReader(filename))
                    {
                        string line = reader.ReadLine();
                        if (line != null)
                        {
                            string[] settings = line.Split(',');
                            if (settings.Length == 2)
                            {
                                txbMinSpeedLkna.Text = settings[0].Trim();
                                txbMaxSpeedLkna.Text = settings[1].Trim();
                                // Optionally, you can also update other controls or perform additional actions here
                            }
                            else
                            {
                                MessageBox.Show("Invalid file format. Please make sure the file contains two comma-separated values.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("The selected file is empty.", "Empty File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while reading the file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Logs the finishing order of a racer.
        private void LogFinishOrder(string racerName, int finishOrder)
        {
            // Set the text color to black for logging
            rtbLoggingLkna.SelectionColor = Color.Black;

            // Append the racer's name and finish order to the logging rich text box
            rtbLoggingLkna.AppendText($"{racerName} finished in position {finishOrder}\n");
        }

        private void tmrResetAnimation_Tick(object sender, EventArgs e)
        {

            const int animationStep = 1;

            // Move each picture box towards its target X position
            MovePictureBoxTowardsInitial( pbxStretch1Lkna, targetXPos, animationStep);
            MovePictureBoxTowardsInitial( pbxStretch2Lkna, targetXPos, animationStep);
            MovePictureBoxTowardsInitial( pbxStretch3Lkna, targetXPos, animationStep);
            MovePictureBoxTowardsInitial( pbxStretch4Lkna, targetXPos, animationStep);
            MovePictureBoxTowardsInitial( pbxRacer1Lkna, targetXPos, animationStep);
            MovePictureBoxTowardsInitial( pbxRacer2Lkna, targetXPos, animationStep);
            MovePictureBoxTowardsInitial( pbxRacer3Lkna, targetXPos, animationStep);
            MovePictureBoxTowardsInitial( pbxRacer4Lkna, targetXPos, animationStep);

            // Check if all picture boxes have reached their target positions
            if (pbxStretch1Lkna.Left == targetXPos &&
                pbxStretch2Lkna.Left == targetXPos &&
                pbxStretch3Lkna.Left == targetXPos &&
                pbxStretch4Lkna.Left == targetXPos &&
                pbxRacer1Lkna.Left == targetXPos &&
                pbxRacer2Lkna.Left == targetXPos &&
                pbxRacer3Lkna.Left == targetXPos &&
                pbxRacer4Lkna.Left == targetXPos)
            {
                // Stop the reset animation timer
                tmrResetAnimation.Enabled = false;
            }
        }

        private void MovePictureBoxTowardsInitial( PictureBox pictureBox, int targetXPos, int animationStep)
        {
            // Move the picture box towards its target X position
            if (pictureBox.Left > targetXPos)
            {
                pictureBox.Left -= 10;
            }
            else if (pictureBox.Left < targetXPos)
            {
                pictureBox.Left += animationStep;
            }
        }

        private void TrackBar_ValueChanged(object sender, EventArgs e)
        {
            // Get the current values
            int minValue = trackBar.Value;
            int maxValue = minValue + minDifference;

            // Check if the maximum value exceeds the trackbar maximum
            if (maxValue > trackBar.Maximum)
            {
                maxValue = trackBar.Maximum;
                minValue = maxValue - minDifference;
            }

            // Update the text boxes with the new values
            txbMinSpeedLkna.Text = minValue.ToString();
            txbMaxSpeedLkna.Text = maxValue.ToString();
        }

        private void btnUpdateNameLkna_Click(object sender, EventArgs e)
        {
            showNames();
            nameChangelkna();
        }

        private void showNames()
        {
            lblNameRacer1Lkna.Text = obRacerOne.racerName;
            lblNameRacer2Lkna.Text = obRacerTwo.racerName;
            lblNameRacer3Lkna.Text = obRacerThree.racerName;
            lblNameRacer4Lkna.Text = obRacerFour.racerName;

            txbRacerOneNameLkna.Text = obRacerOne.racerName;
            txbRacerTwoNameLkna.Text = obRacerTwo.racerName;
            txbRacerThreeNameLkna.Text = obRacerThree.racerName;
            txbRacerFourNameLkna.Text = obRacerFour.racerName;
        }

        private void nameChangelkna()
        {
            obRacerOne.racerName = txbRacerOneNameLkna.Text;
            obRacerTwo.racerName = txbRacerTwoNameLkna.Text;
            obRacerThree.racerName = txbRacerThreeNameLkna.Text;
            obRacerFour.racerName = txbRacerFourNameLkna.Text;
        }
    }
}