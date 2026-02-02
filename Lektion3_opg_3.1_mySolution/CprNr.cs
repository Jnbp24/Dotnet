using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    internal class CprNr
    {
        public CprNr(string birthdate, string securityNumber)
        {
            this.BirthDate = birthdate;
            this.SecurityNumber = securityNumber;
        }

        public string BirthDate { get; set; }
        public string SecurityNumber { get; set; }

        public override bool Equals(object obj)
        {
            if (!(obj is CprNr))
            {
                return false;
            }
            CprNr obj1 = (CprNr)obj;
            return BirthDate.Equals(obj1.BirthDate) && SecurityNumber.Equals(obj1.SecurityNumber);
        }
        public override int GetHashCode()
        {
            return BirthDate.GetHashCode() + SecurityNumber.GetHashCode();
        }

        public override string ToString()
        {
            return "Birthdate: " + BirthDate + "Security Number: " + SecurityNumber;
        }
    }
}
