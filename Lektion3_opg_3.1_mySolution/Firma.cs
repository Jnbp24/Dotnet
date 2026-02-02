using System;
using System.Collections.Generic;
using System.Text;

namespace Lektion3_opg_3._1_mySolution
{
    internal class Firma : IHasAddress
    {
        public Firma(string name, Addresse address)
        {
            this.Name = name;
            this.Address = address;
        }

        public string Name { get; set; }
        public Addresse Address { get; set; }
    }
}
