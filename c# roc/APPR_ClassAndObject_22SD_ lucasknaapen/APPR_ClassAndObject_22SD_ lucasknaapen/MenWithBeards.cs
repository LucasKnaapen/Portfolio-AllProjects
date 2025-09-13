using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPR_ClassAndObject_22SD__lucasknaapen
{
    internal class MenWithBeards
    {
        public string sailerName = "";
        private string sailerRank = "";
        private int sailerAgeYears = 0;

        public string SailerRank
        {
            get { return sailerRank; }
            set { sailerRank = value; }
        }

        public int SailerAgeYears
        {
            get { return sailerAgeYears; }
            set { sailerAgeYears = value; }
        }

        public string GetSailerAgeInYears()
        {
            return SailerAgeYears.ToString();
        }

        public string About()
        {
            return "created by lucas";
        }
    }
}
