using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Runtime.InteropServices;
using System.Diagnostics;

namespace APPR_Sound_lucas_23SD_WstSample.zip
{
    public partial class Form1 : Form
    {
        [DllImport("winmm.dll")]

        private static extern int mciSendString(string strCommand, StringBuilder strReturn, int iReturnLength, IntPtr hwndCall);

        bool audioIsGestopt;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "The Sound";
        }

        private void btnmoofLkna_Click(object sender, EventArgs e)
        {
            stopAudio();
            playMoof();
        }

        private void btntempleLkna_Click(object sender, EventArgs e)
        {
            stopAudio();
            playTemple();
        }
        private void playTemple ()
        {
            if (cbxsoundLnka.Checked == false)
            {
                string m_location;
                if (audioIsGestopt == false)
                {
                    UpdateInformatie("AUDIO IS NOG NIET GESTOPT!!\n");
                }
                m_location = Application.StartupPath;

                m_location = m_location + "\\..\\..\\snd\\Temple.aiff";
                UpdateInformatie("plaats van het geluidje:\n");
                UpdateInformatie(m_location + "\n");

                mciSendString("open \"" +m_location + "\" type mpevideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);

                audioIsGestopt = false;
            }
        }
        private void stopAudio()
        {
            if (cbxsoundLnka.Checked == false)
            {
                UpdateInformatie("stop Audio!\n");
                mciSendString("close MediaFile", null, 0, IntPtr.Zero);

                audioIsGestopt= false;
            }
        }
        private void playMoof()
        {
            if (cbxsoundLnka.Checked == false)
            {
                string m_location;
                if (audioIsGestopt == false)
                {
                    UpdateInformatie("AUDIO IS NOG NIET GESTOPT!!\n");
                }
                m_location = Application.StartupPath;

                m_location = m_location + "\\..\\..\\snd\\moof.aiff";
                UpdateInformatie("plaats van het geluidje:\n");
                UpdateInformatie(m_location + "\n");

                mciSendString("open \"" + m_location + "\" type mpevideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);

                audioIsGestopt = false;
            }
        }
        private void UpdateInformatie(string a_info)
        {
            rbtloggingLkna.AppendText(a_info);
            rbtloggingLkna.ScrollToCaret();
        }

        private void btnclearLkna_Click(object sender, EventArgs e)
        {
            rbtloggingLkna.Clear();
        }

        private void cbxwraptextLkna_CheckedChanged(object sender, EventArgs e)
        {
            rbtloggingLkna.WordWrap = cbxwraptextLkna.Checked;
        }
    }
}
