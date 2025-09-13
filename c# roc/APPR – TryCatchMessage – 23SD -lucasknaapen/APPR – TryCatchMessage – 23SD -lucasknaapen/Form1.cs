using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPR___TryCatchMessage___23SD__lucasknaapen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "years to days";
        }

        private void btnConvertAgeInYearsToDayslkna_Click(object sender, EventArgs e)
        {
            double m_ageInYearslkna = 0;
            double m_ageInDayslkna = 0;
            double m_ageInMonthslkna = 0;

            try
            {
                m_ageInYearslkna = Convert.ToDouble(txbAgelnYeardlkna.Text);
                m_ageInMonthslkna = Convert.ToDouble(txbmonthslkna.Text);
                m_ageInYearslkna += m_ageInMonthslkna / 12;
                m_ageInDayslkna = m_ageInYearslkna * 365;
                
                lblAgeInDays.Text = m_ageInDayslkna.ToString();
               
            }
            catch 
            {
                MessageBox.Show("the value entered is not numeric or has a wrong country fomat.", "error");
            }
        }
    }
}
