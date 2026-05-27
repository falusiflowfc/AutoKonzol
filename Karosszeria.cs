using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol
{
    internal class Karosszeria
    {
        public int KarosszeriaID { get; set; }
        public string KarosszeriaNev { get; set; }
        public Karosszeria(int karosszeriaID, string karosszeriaNev)
        {
            KarosszeriaID = karosszeriaID;
            KarosszeriaNev = karosszeriaNev;
        }

        public override string ToString()
        {
            return $"{KarosszeriaNev}";
        }
    }
}
