using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_gyakorlas
{
    internal class Gyumolcs
    {
        public string Nev {  get; set; }
        public double Suly { get; set; }
        public string Szin { get; set; }
        public int Ar {  get; set; }

        public Gyumolcs(string nev, double suly, string szin, int ar) 
        {
            Nev = nev;
            Suly = suly;
            Szin = szin;
            Ar = ar;
        }
    }
}
