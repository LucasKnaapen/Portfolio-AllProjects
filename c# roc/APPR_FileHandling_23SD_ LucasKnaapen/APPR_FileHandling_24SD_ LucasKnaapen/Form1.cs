using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;

using System.Diagnostics;
using APPR_FileHandling_22SD_WorksheetPrep;
namespace APPR_FileHandling_24SD__LucasKnaapen
{
    public partial class Form1 : Form
    {
        SaveFileDialog diaFileSave = new SaveFileDialog();
        OpenFileDialog diaFileOpen = new OpenFileDialog();
        csSubscriptionForm obMemberOne = new csSubscriptionForm(0, "Jan", "Rotterdam", "kapitein");

        string relativeFileDirectory= "";
        string storedFileName = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            relativeFileDirectory = Application.StartupPath + "\\..\\..\\doc\\";

            this.Text = "FileHandeling with member class";
        }

        private void btnGenarateTextLkna_Click(object sender, EventArgs e)
        {
            rtbLoggingLkna.AppendText(obMemberOne.memberNr.ToString() + ";" +
                                      obMemberOne.memberName + ";" +
                                      obMemberOne.memberCity + ";" +
                                      obMemberOne.memberOccupation + ";\n");
        }

        private void btnWriteFileAsLkna_Click(object sender, EventArgs e)
        {
            diaFileSave.FileName = "test.txt"; // default file name in the dialogbox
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

        private void WriteFile()
        {
            using (StreamWriter SettingsRecorder = new StreamWriter(relativeFileDirectory, true))
            {
                SettingsRecorder.WriteLine(obMemberOne.memberNr.ToString());
                SettingsRecorder.WriteLine(obMemberOne.memberName);
                SettingsRecorder.WriteLine(obMemberOne.memberCity);
                SettingsRecorder.WriteLine(obMemberOne.memberOccupation);
            }

            
        }

        private void btnClearLkna_Click(object sender, EventArgs e)
        {
            rtbLoggingLkna.Clear();
        }

        private void btnReadFileLkna_Click(object sender, EventArgs e)
        {
            string m_filenameAndLocation;
            diaFileOpen.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            diaFileOpen.ShowDialog();
            m_filenameAndLocation = diaFileOpen.FileName;
            StreamReader SettingsLoader = new StreamReader(m_filenameAndLocation);
            obMemberOne.memberNr = Convert.ToInt32(SettingsLoader.ReadLine()); obMemberOne.memberName = SettingsLoader.ReadLine(); obMemberOne.memberCity = SettingsLoader.ReadLine();
            obMemberOne.memberOccupation = SettingsLoader.ReadLine();
            SettingsLoader.Close();
        }

        private void btnHelpLkna_Click(object sender, EventArgs e)
        {
            string fileName = "Kerst.pdf";
            string filePath = Path.Combine(relativeFileDirectory, fileName);

            if (File.Exists(filePath))
            {
                Process.Start(filePath);
            }
            else
            {
                MessageBox.Show("File not found: " + filePath, "Error");
            }
        }

        private void btnChangeMemberNameLkna_Click(object sender, EventArgs e)
        {
            if (cbbMemberNumberLkna.Text == obMemberOne.memberNr.ToString())
            {
                obMemberOne.memberName = txbMemberNameLkna.Text; 
                rtbLoggingLkna.AppendText("Member 0 modified" + "\n");
            }
            else
            {
                MessageBox.Show("no other members implemented!", "ERROR");
            }
        }
    }
}
