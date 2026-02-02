using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    public struct Time
    {
        private Time(string hour, string minutes, string seconds)
        {
            _maxSeconds = 24 * 3600;

            int hoursCalc = int.Parse(hour);
            int minutesCalc = int.Parse(minutes);
            int secondsCalc = int.Parse(seconds);

            _secondsSinceMidnight = hoursCalc * 3600 + minutesCalc * 60 + secondsCalc;
        }

        // Constructor for "HH:MM:SS" format
        public Time(string time)
            : this(
                time.Substring(0, 2),   // hour
                time.Substring(3, 2),   // minute
                time.Substring(6, 2)    // second
              )
        {}

        public int _secondsSinceMidnight;
        public int _maxSeconds;
        public int Hour
        {
            set
            {
                int hour = value;
                int temp = _secondsSinceMidnight % 3600;
                _secondsSinceMidnight = (temp + hour * 3600) % _maxSeconds;
            }
            get { return _secondsSinceMidnight / 3600; }

        }
        public int Minutes
        {
            set
            {
                int minutes = value;

                int currentSeconds = Seconds;
                int currentHours = Hour;

                _secondsSinceMidnight =
                    (currentHours * 3600) +
                    (minutes * 60) +
                    currentSeconds;
            }
            get
            {
                return (_secondsSinceMidnight / 60) % 60;
            }
        }


        public int Seconds
        {
            set
            {
                int seconds = value;
                int currentMinutes = Minutes;
                int currentHours = Hour;

                _secondsSinceMidnight =
                    (currentHours * 3600) +
                    (currentMinutes * 60) +
                    seconds;

            }
            get
            {
                return _secondsSinceMidnight % 60;
            }
        }

        public override string ToString()
        {
            return $"{ Hour}:{ Minutes}:{ Seconds}";
        }
    }
}
