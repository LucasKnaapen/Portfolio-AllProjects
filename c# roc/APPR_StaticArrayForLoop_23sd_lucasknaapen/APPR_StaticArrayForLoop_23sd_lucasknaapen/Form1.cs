using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR_StaticArrayForLoop_23sd_lucasknaapen
{
    public partial class Form1 : Form
    {
        string[] sialorNames = new string[4] {"Jan", "Piet", "Tjores", "Korneel"};
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int m_index = 0; m_index < sialorNames.Length; m_index++)
            {
                cbbIndexLkna.Items.Add(m_index.ToString());
            }
        }

        private void btnShowAllLkna_Click(object sender, EventArgs e)
        {
            int m_nrOfSialors = 0;
            m_nrOfSialors = sialorNames.Length;

            for (int m_index = 0; m_index < sialorNames.Length; m_index++)
            {
                rbtNamesLkna.AppendText(sialorNames[m_index] + "\n");
            }
        }

        private void txbFindLkna_TextChanged(object sender, EventArgs e)
        {
            for (int m_index = 0; m_index < sialorNames.Length; m_index++)
            {
                if (sialorNames[m_index].IndexOf(txbFindLkna.Text) >= 0)
                {
                    rbtNamesLkna.AppendText(sialorNames[m_index]);
                }
            }
        }

        private void cbbIndexLkna_SelectedIndexChanged(object sender, EventArgs e)
        {
            int m_index = 0;

            m_index = Convert.ToInt32(cbbIndexLkna.Text);

            txbNamesLkna.Text = sialorNames[m_index];
        }

        private void btnModifyNameLkna_Click(object sender, EventArgs e)
        {
            int m_index = 0;

            m_index = Convert.ToInt32(cbbIndexLkna.Text);

            sialorNames[m_index] = txbNamesLkna.Text;
        }

        private void rbtNamesLkna_DoubleClick(object sender, EventArgs e)
        {
            rbtNamesLkna.Clear();
        }

        private void rbtNamesLkna_Click(object sender, EventArgs e)
        {
            int m_index = 0;

            m_index = rbtNamesLkna.GetLineFromCharIndex(rbtNamesLkna.SelectionStart);

            lblSelectedLineLkna.Text = m_index.ToString();
        }
    }
}
