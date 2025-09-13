using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
//for the Arduino Serial project
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using APPR_Astroidinator_23SD_WstPrepSerTabs;
namespace arduino_appr_lucasknaapen
{
    /*list<>*/
    public partial class fmArduinoSerialConnect : Form
    {
        fmLogging fmLoggingWindow = new fmLogging();

        List<csAstroid> obAstroids = new List<csAstroid>();
        List<csPhotonTorpedo> obTorpedo = new List<csPhotonTorpedo>();

        private delegate void SafeCallDelegate();

        String receivedString = "";
        String receivedStringLast = "";
        bool dialogShown = false;
        bool keyFromArduino = false;
        int flakHorPosition = 560;
        int flakVertPosition = 22;
        string pressedKey;
        string playerName;
        int torpedoNr = 0;
        int hits = 0;
        double miss = 0;


        public fmArduinoSerialConnect()
        {
            InitializeComponent();
        }

        private void fmArduinoSerialConnect_Load(object sender, EventArgs e)
        {
            this.Text = Application.ProductName;

            this.Left = 100;
            this.Top = 100;

            InitTabs();

            createAstroids();
        }

        private void InitTabs()
        {
            //setup the tabcontrol that the tabs will not show, dirty trick but..
            tbcMain.Appearance = TabAppearance.FlatButtons;
            tbcMain.ItemSize = new Size(0, 1);
            tbcMain.SizeMode = TabSizeMode.Fixed;
            tbcMain.SelectedTab = tbpStartUpScreen;
        }

        #region Serial Handling and basics
        public void PrintLn(string a_text, string a_color)
        {
            string m_color;

            m_color = a_color.ToUpper();//eliminate a possible problem of the letter casing

            switch (a_color)
            {
                case "R": rtbLogging.SelectionColor = Color.Red; break;
                case "G": rtbLogging.SelectionColor = Color.Green; break;
                case "B": rtbLogging.SelectionColor = Color.Blue; break;
                case "Y": rtbLogging.SelectionColor = Color.Orange; break;
                default: rtbLogging.SelectionColor = Color.Black; break;
            }

            rtbLogging.AppendText(a_text + "\n");
            rtbLogging.ScrollToCaret();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void btnScanPortsDkal_Click(object sender, EventArgs e)
        {
            ScanComPortsDkal();

            //btnSerialPortOpenDkal.Enabled = true;
        }

        private void ScanComPortsDkal()
        {
            String[] ports = SerialPort.GetPortNames();
            Array.Sort(ports);
            string m_portWithOutLastCharacter;

            if (serialPortArduinoConnection.IsOpen)
            {
                PrintLn("Connection was open. Closing..", "B");
                serialPortArduinoConnection.Close();
            }
            cbbSerialPortsDkal.Items.Clear();

            foreach (String port in ports)
            {
                if (cbSelectIfDangerShieldIsUsed.Checked == true)
                {
                    m_portWithOutLastCharacter = port.Substring(0, port.Length - 1);
                }
                else
                {
                    m_portWithOutLastCharacter = port;
                }

                cbbSerialPortsDkal.Items.Add(m_portWithOutLastCharacter);
                PrintLn("Found port:" + m_portWithOutLastCharacter.ToString(), "W");
            }

            //if (cbbBaudRateDkal.Items.Count > 0)
            //{
            //	cbbSerialPortsDkal.Text = "Select!";
            //	cbbSerialPortsDkal.Enabled = true;
            //}
            //else
            //{
            //	cbbSerialPortsDkal.Text = "N.A.";
            //	cbbSerialPortsDkal.Enabled = false;

            //	PrintLn("ERROR: no ports found!", "R");
            //}
        }

        private void btnSerialPortOpenDkal_Click(object sender, EventArgs e)
        {
            if (!serialPortArduinoConnection.IsOpen)
            {
                try
                {
                    serialPortArduinoConnection.Open();

                    Thread.Sleep(200); //wait 100 ms to open port

                    this.Text = "Main - using com port: " + cbbSerialPortsDkal.Text;
                    PrintLn("Using com port: " + cbbSerialPortsDkal.Text, "W");
                }
                catch
                {
                    //MessageBox.Show("ERROR. Please make sure that the correct port was selected, and the device, plugged in.", "Serial port", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    PrintLn("ERROR: Please make sure that the correct port was selected, and the device, plugged in.", "R");
                }
            }
        }

        private void cbbSerialPortsDkal_SelectedIndexChanged(object sender, EventArgs e)
        {
            serialPortArduinoConnection.PortName = cbbSerialPortsDkal.Text;

            PrintLn("Port selected: " + serialPortArduinoConnection.PortName, "W");
            PrintLn("Default baudrate: " + serialPortArduinoConnection.BaudRate.ToString(), "W");

            cbbBaudRateDkal.Text = serialPortArduinoConnection.BaudRate.ToString();

            //btnSerialPortOpenDkal.Enabled = true;
        }

        private void cbbBaudRateDkal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbBaudRateDkal.Text != "select..")
            {
                serialPortArduinoConnection.BaudRate = Convert.ToInt32(cbbBaudRateDkal.Text);
                btnSerialPortOpenDkal.Enabled = true;
                PrintLn("Selected baudrate: " + serialPortArduinoConnection.BaudRate.ToString(), "W");
            }
            else
            {
                PrintLn("ERROR: Select the correct baudrate!", "R");
            }
        }

        public void WriteArduino(string a_action)
        {
            int m_length = a_action.Length;
            char[] m_data = new char[m_length];

            String m_carriageReturn = "\r";
            char[] m_cr = new char[2];

            String m_newLine = "\n";
            char[] m_nl = new char[2];

            for (int m_index = 0; m_index < m_length; m_index++)
            {
                m_data[m_index] = Convert.ToChar(a_action[m_index]);
            }

            for (int m_index = 0; m_index < 1; m_index++)
            {
                m_cr[m_index] = Convert.ToChar(m_carriageReturn[m_index]);
            }

            for (int m_index = 0; m_index < 1; m_index++)
            {
                m_nl[m_index] = Convert.ToChar(m_newLine[m_index]);
            }

            if (serialPortArduinoConnection.IsOpen == true)
            {
                serialPortArduinoConnection.Write(m_data, 0, m_length);

                if (cbxCarriageReturn.Checked == true)
                {
                    serialPortArduinoConnection.Write(m_cr, 0, 2);
                }

                if (cbxNewLine.Checked == true)
                {
                    serialPortArduinoConnection.Write(m_nl, 0, 2);
                }

                PrintLn("Transmitted message from Main: " + a_action, "Y");
            }
            else
            {
                //MessageBox.Show("ERROR. Please make sure that the correct port was selected, and the device, plugged in.", "Serial port", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PrintLn("ERROR. Please make sure that the correct port was selected, and the device, plugged in.", "R");
            }
        }
        private void serialPortArduinoConnection_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //delegate void SafeCallDelegate(long prime);
            //if (PrimeListBox.InvokeRequired)
            //{
            //	var d = new SafeCallDelegate(SendToUI);
            //	PrimeListBox.Invoke(d, new object[] { prime });
            //}
            //else
            //{
            //	PrimeListBox.Items.Add(prime.ToString());
            //}
            HandleReceivedData();
        }

        private void HandleReceivedData()
        {
            if (serialPortArduinoConnection.IsOpen)
            {
                try
                {
                    if (rtbLogging.InvokeRequired) //check if this is the same thread
                    {
                        var d = new SafeCallDelegate(HandleReceivedData);
                        rtbLogging.Invoke(d, new object[] { });//allow changes in this thread from another thread
                    }
                    else
                    {
                        receivedString = serialPortArduinoConnection.ReadLine();
                        PrintLn(receivedString, "G");
                        //receivedString = string.Empty;
                    }
                }
                catch
                {
                    PrintLn("ERROR: Time out of: " + serialPortArduinoConnection.ReadTimeout.ToString() + "ms. Data read failed", "R");
                }
            }
        }
        public string ReadArduino()
        {
            UpdateReceivedString();

            return receivedString;
        }

        private void OldUpdateReceivedString()
        {
            if (receivedString != "")
            {
                if (receivedString != receivedStringLast)
                {
                    PrintLn(receivedString, "G");
                }


                receivedStringLast = receivedString;
            }
        }

        private void UpdateReceivedString()
        {
            if (receivedString != receivedStringLast)
            {
                PrintLn(receivedString, "G");
            }

            receivedStringLast = receivedString;
        }

        private void rtbLogging_DoubleClick(object sender, EventArgs e)
        {
            rtbLogging.Clear();
        }

        private void btClearInOutBuffer_Click(object sender, EventArgs e)
        {
            serialPortArduinoConnection.DiscardInBuffer();
            serialPortArduinoConnection.DiscardOutBuffer();

            PrintLn("IN and out buffers discarded", "B");
        }

        private void btnAboutDkal_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Created by : lucas knaapen\n" +
                            "Initial: 14aug2020" +
                            "Last update: 18apr2024" +
                            "Information: The Windows Forms Game Application is a standalone desktop game where users control a flak gun to shoot down asteroids",
                            "About..", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStartApplication_Click(object sender, EventArgs e)
        {
            tbcMain.SelectedTab = tbpAstroidinatorByLucas;
            /*updateGame();*/
        }
        private void msiLogging_Click(object sender, EventArgs e)
        {
            if (msiLogging.Checked)
            {
                fmLoggingWindow.Show();
                msiLogging.Text = "Logging*";
            }
            else
            {
                fmLoggingWindow.Hide();
                msiLogging.Text = "Logging";
            }
        }

        private void msiScaQuit_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Clicking OK will close the application. Since nothing is saved your work will be lost.",
                                                "Quit?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (DialogResult == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void msiViewTestGround_Click(object sender, EventArgs e)
        {
            tbcMain.SelectedTab = tbpTestGround;
        }

        private void msiViewCustom_Click(object sender, EventArgs e)
        {
            tbcMain.SelectedTab = tbpAstroidinatorByLucas;
        }

        private void msiHelp_Click(object sender, EventArgs e)
        {

        }

        private void msiQuickGuide_Click(object sender, EventArgs e)
        {
            tbcMain.SelectedTab = tbpQuickGuide;
        }

        private void msiViewSerialCommunication_Click(object sender, EventArgs e)
        {
            tbcMain.SelectedTab = tbpSerCom;
        }
        #endregion

        //THIS WAY THE REGION BOUNDARIES CAN BE FOUND EASIER

        #region Test Ground

        private void btnWrite_Click(object sender, EventArgs e)
        {
            ExecuteWriteAfterEnter();
        }

        private void ExecuteWriteAfterEnter()
        {
            WriteArduino(txbWriteCustom.Text);
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            lblReturned.Text = ReadArduino();
        }


        private void btnWriteDefault_Click(object sender, EventArgs e)
        {
            String m_testText = "Test";

            WriteArduino(m_testText);
            lblSent.Text = m_testText;
        }

        private void btnResetArduino_Click(object sender, EventArgs e)
        {
            WriteArduino("Reset");
        }

        private void txbWriteCustom_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ExecuteWriteAfterEnter();
            }
        }

        #endregion

        //THIS WAY THE REGION BOUNDARIES CAN BE FOUND EASIER

        #region Custom
        // Method to handle keyboard input for the game
        private void handelGameKeys()
        {
            bool hitAstroid = false;

            // Loop through each asteroid
            foreach (csAstroid m_astroid in obAstroids)
            {
                // Check if the crosshair intersects with the asteroid
                if (pnlCroshairLkna.Bounds.IntersectsWith(m_astroid.pnlAstroid.Bounds))
                {
                    pnlCroshairLkna.BackColor = Color.Black; // Change crosshair color
                    hitAstroid = true;
                    break;
                }
            }

            // If no asteroid is hit, reset crosshair color
            if (!hitAstroid)
            {
                pnlCroshairLkna.BackColor = Color.LightCyan;
            }
        }

        // Method to control the movement of the "flak" object
        private void controlFlak()
        {
            string m_arduinoCommand = "";

            // If input is from Arduino, read the command
            if (keyFromArduino == true)
            {
                m_arduinoCommand = ReadArduino();
                // Process the command
                if (m_arduinoCommand.Length > 1)
                {
                    m_arduinoCommand = m_arduinoCommand.ToUpper().Substring(0, 1);
                }
                else
                {
                    m_arduinoCommand = "";
                }
            }
            else // Input is from keyboard
            {
                m_arduinoCommand = pressedKey;
            }

            // Process the command and move the flak accordingly
            switch (pressedKey)
            {
                case "W": // Move up
                    if (flakVertPosition > pnlFlakBatteryLkna.Top - 10)
                    {
                        flakVertPosition--;
                    }
                    break;

                case "A": // Move left
                    if (flakHorPosition > pnlFlakBatteryLkna.Left + pbxGameFieldLkna.Width - 1151)
                    {
                        flakHorPosition--;
                    }
                    break;

                case "S": // Move down
                    if (flakVertPosition < pnlFlakBatteryLkna.Bottom)
                    {
                        flakVertPosition++;
                    }
                    break;

                case "D": // Move right
                    if (flakHorPosition < pnlFlakBatteryLkna.Left)
                    {
                        flakHorPosition++;
                    }
                    break;
            }

            // Update flak position
            pnlFlakLkna.Left = flakHorPosition;
            pnlFlakLkna.Top = flakVertPosition;
            pnlCroshairLkna.Top = flakVertPosition + 15;
            pnlCroshairLkna.Left = flakHorPosition - pnlCroshairLkna.Width;
        }

        // Method to detect collisions between photon torpedoes and asteroids
        private async Task detectColision()
        {
            foreach (csPhotonTorpedo m_torpedo in obTorpedo.ToList())
            {
                foreach (csAstroid m_astroid in obAstroids)
                {
                    // Check collision with asteroids
                    if (m_torpedo.pnlPhotoTorpedo.Bounds.IntersectsWith(m_astroid.pnlAstroid.Bounds))
                    {
                        hits++; // Increment hits
                                // Remove torpedo and reset its position
                        pbxGameFieldLkna.Controls.Remove(m_torpedo.pnlPhotoTorpedo);
                        m_torpedo.pnlPhotoTorpedo.Location = new Point(0, 0);

                        // Play collision sound
                        PlayAstroidCollisionSound("../../../doc/collision.wav");
                        // Change asteroid color and wait
                        m_astroid.pnlAstroid.BackColor = Color.DarkViolet;
                        await Task.Delay(200);
                        m_astroid.GenerateAstroidPosition(); // Generate new asteroid position
                    }

                    // Check collision with miss zone
                    if (m_torpedo.pnlPhotoTorpedo.Bounds.IntersectsWith(pnlMissLkna.Bounds))
                    {
                        miss += 0.05; // Increment miss counter
                        pbxGameFieldLkna.Controls.Remove(m_torpedo.pnlPhotoTorpedo); // Remove torpedo
                    }
                }
            }

            // Update hit and miss counters
            lblHitsLkna.Text = hits.ToString();
            lblMissCounterLkna.Text = miss.ToString();
        }

        // Method to quit the game if miss counter reaches a certain value
        private void quitWithMiss()
        {
            // Check if miss counter reaches threshold and dialog is not shown
            if (miss == 10 && !dialogShown)
            {
                dialogShown = true;
                // Show confirmation dialog
                DialogResult result = MessageBox.Show("Are you sure you want to quit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes) // If user confirms, exit application
                {
                    Application.Exit();
                }
                else // If user cancels, reset counters and stop game timer
                {
                    miss = 0;
                    hits = 0;
                    lblHitsLkna.Text = hits.ToString();
                    lblMissCounterLkna.Text = miss.ToString();
                    tmrMain.Enabled = false;
                }
            }
        }

        // Method to play collision sound
        private void PlayAstroidCollisionSound(string filePath)
        {
            try
            {
                // Play sound
                SoundPlayer player = new SoundPlayer(filePath);
                player.Play();
            }
            catch (Exception ex)
            {
                // Handle exceptions
                MessageBox.Show("Error playing collision sound: " + ex.Message);
            }
        }

        // Method to respawn asteroids
        private void respawnAstroids()
        {
            foreach (csAstroid m_obAstoid in obAstroids)
            {
                // Check asteroid position and generate new position if necessary
                if (m_obAstoid.pnlAstroid.Left >= pnlFlakBatteryLkna.Left)
                {
                    m_obAstoid.GenerateAstroidPosition();
                }
            }
        }

        // Method to update the game state
        private void updateGame()
        {
            // Handle game logic
            handelGameKeys();
            moveAdtroid();
            controlFlak();
            detectColision();
            controlFiringFlak();
            respawnAstroids();
            quitWithMiss();
        }

        // Method to create asteroids
        private void createAstroids()
        {
            for (int i = 0; i < 10; i++)
            {
                // Create asteroid objects and add them to the game field
                obAstroids.Add(new csAstroid(pbxGameFieldLkna.Top, pbxGameFieldLkna.Top +
                                             pbxGameFieldLkna.Height, pbxGameFieldLkna.Left, pbxGameFieldLkna.Left + 100));

                pbxGameFieldLkna.Controls.Add(obAstroids[i].pnlAstroid);
                obAstroids[i].GenerateAstroidPosition();
            }
        }

        private void moveAdtroid()
        {
            // Move asteroids based on the number of hits
            foreach (csAstroid m_astroid in obAstroids)
            {
                if (hits <= 10)
                {
                    m_astroid.pnlAstroid.Left++;
                }
                else if (hits <= 15)
                {
                    m_astroid.pnlAstroid.Left = m_astroid.pnlAstroid.Left + 2;
                }
                else if (hits <= 20)
                {
                    m_astroid.pnlAstroid.Left = m_astroid.pnlAstroid.Left + 3;
                }
                else if (hits >= 20)
                {
                    m_astroid.pnlAstroid.Left = m_astroid.pnlAstroid.Left + 4;
                }
            }
        }

        private void fmArduinoSerialConnect_KeyDown(object sender, KeyEventArgs e)
        {
            pressedKey = e.KeyCode.ToString();
            label.Text = pressedKey;
        }

        private void fmArduinoSerialConnect_KeyUp(object sender, KeyEventArgs e)
        {
            pressedKey = "";
            label.Text = pressedKey;
        }

        private void tmrMain_Tick(object sender, EventArgs e)
        {
            updateGame();
        }

        private void btnStartTimer_Click(object sender, EventArgs e)
        {
            tmrMain.Enabled = true;
        }

        // Method to create a photon torpedo
        private void CreateTopedo()
        {
            // Create a new photon torpedo and add it to the list
            obTorpedo.Add(new csPhotonTorpedo(pnlFlakLkna.Top, pnlFlakLkna.Height, pnlFlakLkna.Left));
            // Add the torpedo's control to the game field
            pbxGameFieldLkna.Controls.Add(obTorpedo[torpedoNr].pnlPhotoTorpedo);
            // Generate the torpedo
            obTorpedo[torpedoNr].GeneratePhotonTorpedo();

            // Add the crosshair control to the game field
            pbxGameFieldLkna.Controls.Add(pnlCroshairLkna);
            // Send the crosshair to the back so it's behind other controls
            pnlCroshairLkna.SendToBack();

            // Update torpedo number
            torpedoNr = obTorpedo.Count;
        }

        // Method to control the firing of the flak
        private void controlFiringFlak()
        {
            // Move each torpedo horizontally
            foreach (csPhotonTorpedo m_obTorpedo in obTorpedo)
            {
                // Update torpedo's horizontal position
                m_obTorpedo.pnlPhotoTorpedo.Left = m_obTorpedo.photonTorpedoHorPos;
                // Decrease torpedo's horizontal position (simulate movement)
                m_obTorpedo.photonTorpedoHorPos = m_obTorpedo.photonTorpedoHorPos - 3;
            }
        }


        private void pbxGameFieldLkna_MouseClick(object sender, MouseEventArgs e)
        {
            CreateTopedo();
        }

        private void tbcMain_Click(object sender, EventArgs e)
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

        private void msiManualLkna_Click(object sender, EventArgs e)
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

        private void msiPlayerLkna_Click(object sender, EventArgs e)
        {
            tbcMain.SelectedTab = tbpPlayer;
        }

        private void btnPlayerNameLkna_Click(object sender, EventArgs e)
        {
            playerName = txbPlayerNameLkna.Text;
            lblPlayerNameLkna.Text = playerName;
            MessageBox.Show("name changed");
        }

        private void releaseNotesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string relativePath = @"../../../doc/release_notes.txt";
            string filePath = Path.Combine(Application.StartupPath, relativePath);

            try
            {
                // Open the specific file using the default associated application
                Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void locationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Application.StartupPath);
        }

        private void rbnKeyFormArduino_CheckedChanged(object sender, EventArgs e)
        {
            keyFromArduino = true;
        }

        private void rbnKeyFromKeyBoard_CheckedChanged(object sender, EventArgs e)
        {
            keyFromArduino = false;
        }

        #endregion

        //THIS WAY THE REGION BOUNDARIES CAN BE FOUND EASIER
    }
}

