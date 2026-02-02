using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    internal class VaerkFoerer : Mekaniker
    {
        public VaerkFoerer(string navn, Addresse adresse, CprNr cprnr, string medarbejderNummer, DateTime apprenticeTest, decimal hourlyRate, DateTime hiringDate, decimal addOnRate) : base(navn, adresse, cprnr, medarbejderNummer, apprenticeTest, hourlyRate)
        {
        }

        public DateTime HiringDate { get; set; }
        public decimal AddOnRate { get; set; }

        public override decimal CalculateWeeklyPay()
        {
            return base.CalculateWeeklyPay() + HourlyRate;
        }
    }
}
