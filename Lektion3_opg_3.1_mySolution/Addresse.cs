using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    internal class Addresse
    {
        public Addresse(string roadName, string number)
        {
            this.RoadName = roadName;
            this.Number = number;
        }
        public string RoadName { get; set; }
        public string Number { get; set; }

    }
}
