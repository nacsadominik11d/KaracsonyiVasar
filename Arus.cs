using System;
using System.Collections.Generic;
using System.Text;

namespace KaracsonyiVasar
{
    public class Arus
    {
        public string StandNev { get; set; }

        public string Kategoria { get; set; }

        public int BereltNapok { get; set; }

        public int MeretNm { get; set; }

        public bool Diszkivilagitas { get; set; }

        public Arus(string sor)
        {
            string[] adatok = sor.Split(";");
            StandNev = adatok[0];
            Kategoria = adatok[1];
            BereltNapok = int.Parse(adatok[2]);
            MeretNm = int.Parse(adatok[3]);
            Diszkivilagitas = bool.Parse(adatok[4]);
        }

        public double FizetendoOsszeg()
        {
            int oradij = 0;
            int kategoriadij = 0;

            if (Kategoria == "GASZTRO")
            {
                kategoriadij = 2500 * MeretNm;
            }
            else if (Kategoria == "KEZMUVES")
            {
                kategoriadij = 1800 * MeretNm;
            }

            else if (Kategoria == "AJANDEK")
            {
                kategoriadij = 1800 * MeretNm;
            }

            if (Diszkivilagitas == true)
            {
                oradij = 3000;
            }

            double kedvezmeny = 1;

            if ( BereltNapok >= 20)
            {
                kedvezmeny = 0.9;
            }

            return (oradij + kategoriadij) * kedvezmeny;
        }

        public override string ToString()
        {
            return $"{StandNev} ({Kategoria}) : {BereltNapok} nap , {MeretNm} nm [{Diszkivilagitas}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
