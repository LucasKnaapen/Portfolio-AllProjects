using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPR_ClassAndObject_22SD__lucasknaapen
{
    internal class CcsMannenMetBaarden
    {
        public string sialorName = "";
        public string sialorRank = "";
        private int sialorAgeYears = 0;

        public CcsMannenMetBaarden(string a_sialerName,string a_sialerRank, int a_sialerAgeYears) 
        {
            sialorName = a_sialerName;
            sialorRank = a_sialerRank;
            sialorAgeYears = a_sialerAgeYears;
        }

        public string SialorRank
        {
            get { return sialorRank; }
            set { sialorRank = value; }
        }

        public int SialorAgeInYears
        {
            set { sialorAgeYears = value; }
        }

        public string GetSailorInYears()
        {
            return sialorAgeYears.ToString();
        }

        public string About()
        {
            return "";
        }
    }
}
