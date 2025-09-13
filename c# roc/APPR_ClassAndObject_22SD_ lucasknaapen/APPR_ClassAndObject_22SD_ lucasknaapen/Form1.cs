using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR_ClassAndObject_22SD__lucasknaapen
{
    public partial class Form1 : Form
    {

        List<CcsMannenMetBaarden> obTheShipsCrewNr = new List<CcsMannenMetBaarden>();

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            InitObjects();
        }

        private void InitObjects()
        {

        }
        private void btnSetSailersLkna_Click(object sender, EventArgs e)
        {
            obTheShipsCrewNr.Add(new CcsMannenMetBaarden("jan", "matroos", 19));
            obTheShipsCrewNr.Add(new CcsMannenMetBaarden("Pier", "kapitein", 38));
            obTheShipsCrewNr.Add(new CcsMannenMetBaarden("Tjores", "bootsman", 28));

            UpdateLog("objects data added");
        }

        private void btnGetSailerLkna_Click(object sender, EventArgs e)
        {
            rbtLogLkna.Clear();

            string m_searchText;
            m_searchText = txbSialerNameSetLkna.Text;


            foreach (CcsMannenMetBaarden m_obTheShipsCrewNr in obTheShipsCrewNr)
            {
                if (cbxIgnoreLkna.Checked == false)
                {
                    if (m_obTheShipsCrewNr.sialorName.ToLower().IndexOf(m_searchText.ToLower()) >= 0)
                    {
                        UpdateLog(m_obTheShipsCrewNr.sialorName + "> casing ignored");
                    }
                }
                else
                {
                    if (m_obTheShipsCrewNr.sialorName.IndexOf(m_searchText) >= 0)
                    {
                        UpdateLog(m_obTheShipsCrewNr.sialorName + "> original casing");
                    }
                }
            }
        }

        private void btnGetAllLkna_Click(object sender, EventArgs e)
        {
            rbtLogLkna.Clear();
            foreach(CcsMannenMetBaarden m_obTheShipsCrewNr in obTheShipsCrewNr)
            {
                UpdateLog(
                    m_obTheShipsCrewNr.sialorName + "," +
                    m_obTheShipsCrewNr.sialorRank + "," +
                    m_obTheShipsCrewNr.GetSailorInYears());
            }
        }

        private void btnClearLogLkna_Click(object sender, EventArgs e)
        {
            rbtLogLkna.Clear();
        }

        private void UpdateLog(string a_text)
        {
            rbtLogLkna.ScrollToCaret();
            rbtLogLkna.AppendText(a_text + "\n");
        }

    }
}
