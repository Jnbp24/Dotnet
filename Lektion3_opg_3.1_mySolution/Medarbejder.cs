using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    internal abstract class Medarbejder : IHasAddress
    {
        public Medarbejder(string name, Addresse address, CprNr cprNr, string workerNumber     )
        {
            this.Name = name;
            this.Address = address;
            this.CprNr = cprNr;
            this.WorkerNumber = workerNumber;
            
        }

        public string Name { get; set; }
        public Addresse Address { get; set; }
        public CprNr CprNr { get; set; }
        public string WorkerNumber { get; set; }

        public static int HoursPrWeek()
        {
            return 37;
        }
        public abstract Decimal CalculateWeeklyPay();

        public override string ToString()
        {
            return "Name:" + Name + ", Adresse:" + Address + ", Cpr nummer:" + CprNr + ", Worker number:" + WorkerNumber;
        }
        
    }
}
