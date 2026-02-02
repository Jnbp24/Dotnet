using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    internal class Synsmand : Mekaniker
    {
        public Synsmand(string navn, Addresse adresse, CprNr cprnr, string medarbejderNummer, DateTime apprenticeTest, decimal hourlyRate, int numberOfChecksPrWeek) : base(navn, adresse, cprnr, medarbejderNummer, apprenticeTest, hourlyRate)
        {
            this.NumberOfChecksPrWeek = numberOfChecksPrWeek;
        }

        public int NumberOfChecksPrWeek { get; set; }

        public override decimal CalculateWeeklyPay()
        {
            return 290 * NumberOfChecksPrWeek;
        }

    }
}
