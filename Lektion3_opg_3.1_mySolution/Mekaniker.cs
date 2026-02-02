using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    internal class Mekaniker : Medarbejder
    {
        public Mekaniker(string navn, Addresse adresse, CprNr cprnr, string medarbejderNummer, DateTime apprenticeTest, decimal hourlyRate) : base(navn, adresse, cprnr, medarbejderNummer)
        {
            this.ApprenticeTest = apprenticeTest;
            this.HourlyRate = hourlyRate;
        }

        public DateTime ApprenticeTest { get; set; }
        public decimal HourlyRate { get; set; }

        public override decimal CalculateWeeklyPay()
        {
            return HourlyRate * HoursPrWeek();
        }
    }
}
