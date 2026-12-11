using System;
using System.Collections.Generic;
using System.Text;

namespace DiakokJSON
{
    public class Nev
    {

        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }
        public Nev(string keresztnev, string vezeteknev)
        {
            this.keresztnév = keresztnev;
            this.vezetéknév = vezeteknev;
        }

    }
    public class Diak
    {

        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int sebpénz {  get; set; }
        public string telefonTipus { get; set; } 
        public Diak(Nev név, string telefonszám, string emailcím, int sebpénz, string telefonTipus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.sebpénz = sebpénz;
            this.telefonTipus = telefonTipus;
        }
    }


}
