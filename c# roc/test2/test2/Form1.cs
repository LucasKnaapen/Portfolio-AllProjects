using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR_MysteryNumber_lucasknaapen
{
    public partial class Form1 : Form
    {
        Random genarateRandomValue = new Random();
        int ValueStartAt = 0;
        int ValueStopAt = 0;
        int ValueRandom = 0;
        int m_selectIndex = 0;
        int ValueAttempts = 0;
        int wrongattemptlkna = 0;
        int minpgblkna = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pbxmysterynumberLkna.Visible = true;
            Size = new Size(275, 450);
            gbxinformationLkna.Visible = false;
            gbxplayLkna.Visible = false;
            gbxsetupLkn.Visible = false;
            cbbattemptsLkna.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnstartLkna_Click(object sender, EventArgs e)
        {
            Size = new Size(300, 650);
            pbxmysterynumberLkna.Visible = false;
            btnstartLkna.Visible = false;
            gbxinformationLkna.Visible = true;
            gbxplayLkna.Visible = true;
            gbxsetupLkn.Visible = true;
            gbxsetupLkn.Location = new Point(12, 12);
            gbxplayLkna.Location = new Point(12, 175);
            gbxinformationLkna.Location = new Point(12, 377);
            gbxplayLkna.Enabled = false;
        }

        private void btngoLkna_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txbstartatLkna.Text) || string.IsNullOrEmpty(txbstopatLkna.Text) || string.IsNullOrEmpty(cbbattemptsLkna.Text))
            {
                MessageBox.Show("both start and stop values are requared");
                return;

            }
            else
            {
                gbxplayLkna.Enabled = true;
                gbxsetupLkn.Enabled = false;
                ValueStartAt = Convert.ToInt32(txbstartatLkna.Text);
                ValueStopAt = Convert.ToInt32(txbstopatLkna.Text);


                ValueRandom = genarateRandomValue.Next(ValueStartAt, ValueStopAt);

                label4.Text = ValueRandom.ToString();
            }
        }

        private void cbbattemptsLkna_SelectedIndexChanged(object sender, EventArgs e)
        {
            attemptsselectindex();
        }

        private void attemptsselectindex()
        {
            m_selectIndex = cbbattemptsLkna.SelectedIndex;

            switch (m_selectIndex)
            {
                case 0:
                    ValueAttempts = 5;
                    break;
                case 1:

                    ValueAttempts = 10;
                    break;
                case 2:
                    ValueAttempts = 15;
                    break;
                case 3:

                    ValueAttempts = 20;
                    break;
            }
        }

        private void btnguesLkna_Click(object sender, EventArgs e)
        {
            wrongattemptlkna++;
            --ValueAttempts;

            int maxpgblkna = 100 / ValueAttempts * (ValueAttempts - 1);
            int procentpgblkna = maxpgblkna;
            pgbattemptsLkna.Value = procentpgblkna;


            if (ValueAttempts == 0)
            {
                btnguesLkna.Enabled = false;
            }
            if (Convert.ToInt32(txbmyguesLkna.Text) == ValueRandom)
            {
                MessageBox.Show("gewonnen");
            }
            lblleftLkna.Text = ValueAttempts.ToString();
            lblwrongLkna.Text = wrongattemptlkna.ToString();
        }
    }
}