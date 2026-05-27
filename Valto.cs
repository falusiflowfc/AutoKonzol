using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol
{
    internal class Valto
    {
        public int ValtoID { get; set; }
        public string ValtoNev { get; set; }
        public Valto(int valtoID, string valtoNev)
        {
            ValtoID = valtoID;
            ValtoNev = valtoNev;
        }

        public override string ToString()
        {
            return $"{ValtoNev}";
        }
    }
}
