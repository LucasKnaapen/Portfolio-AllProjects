using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPR_TheRace_23SD_LucasKnaapen
{
    internal class Race
    {
        int tunedRacerMaxSpeed = 0;
        double stepSizePerTick = 0;
        double actualPositionInLane = 0;
        int actualPositionInLaneRounded;

        public string racerName = "";

        public bool racerFinished = false;

        /// <summary>
        /// test 123
        /// </summary>
        private void ResetSpeedSettings()
        {
            int m_setupCounter = 0;

            for (int i = 0; i < 12345678; i++)
            {
                m_setupCounter++;
            }
        }

        public void setSpeed(int a_speedWithBadTuning, int a_speedWithGoodTuning)
        {
            Random generateRacerSpeed = new Random();
            tunedRacerMaxSpeed = generateRacerSpeed.Next(a_speedWithBadTuning, a_speedWithGoodTuning);
            ResetSpeedSettings();
        }

        public void calculateStepSize(double a_laneLengthToFinishLine)
        {
            stepSizePerTick = tunedRacerMaxSpeed / a_laneLengthToFinishLine;
        }

        public void calculateCurrentPosition()
        {
            actualPositionInLane = actualPositionInLane + stepSizePerTick;
            actualPositionInLaneRounded = Convert.ToInt32(actualPositionInLane);
        }

        public void resetPosition(int a_startPosition)
        {
            actualPositionInLane = a_startPosition;
        }

        public double GetStepSizePerTick
        {
            get
            {
                return stepSizePerTick;
            }
        }

        public int GetActualPositionInLaneRounded
        {
            get
            {
                return actualPositionInLaneRounded;
            }
        }
    }
}