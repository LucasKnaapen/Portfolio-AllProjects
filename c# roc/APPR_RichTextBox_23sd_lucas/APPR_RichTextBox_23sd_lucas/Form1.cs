using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR_RichTextBox_23sd_lucas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "RichTextLogging";
        }

        private void btnerrrorLkna_Click(object sender, EventArgs e)
        {
            scrollToCaretLkna();
            rbtloggingLkna.SelectionColor=Color.Red;
            rbtloggingLkna.AppendText("This could be error info!" + "\n");
        }

        private void btnwarningLkna_Click(object sender, EventArgs e)
        {
            scrollToCaretLkna();
            rbtloggingLkna.SelectionColor = Color.Orange;
            rbtloggingLkna.AppendText("This could be warning info!" + "\n");
        }

        private void btnallokLkna_Click(object sender, EventArgs e)
        {
            scrollToCaretLkna();
            rbtloggingLkna.SelectionColor = Color.Green;
            rbtloggingLkna.AppendText("This could be OK info!" + "\n");
        }

        private void btncclearLkna_Click(object sender, EventArgs e)
        {
            scrollToCaretLkna();
            rbtloggingLkna.SelectionColor = Color.Black;
            rbtloggingLkna.AppendText("logging cleared" + "\n");
        }

        private void btninfoLkna_Click(object sender, EventArgs e)
        {
            scrollToCaretLkna();
            rbtloggingLkna.SelectionColor = Color.Blue;
            rbtloggingLkna.AppendText("Created by lucas!" + "\n");
        }

        private void scrollToCaretLkna()
        {
            if (cbxscrolltocaretLkna.Checked == true) 
            {
                rbtloggingLkna.ScrollToCaret();
            }
        }
    }
}
