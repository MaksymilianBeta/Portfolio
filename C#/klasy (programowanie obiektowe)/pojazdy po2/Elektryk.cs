using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pojazdy_po2
{
    internal class Elektryk : Pojazd
    {
        //pola
        public int pojemnosc_baterii { set; get; }
        public int zasieg { set; get; }

        //konstruktor
        public Elektryk(string marka, string model, int rok, int vmax, int pojemnosc_baterii, int zasieg) : base(marka, model, rok, vmax)
        {
            this.pojemnosc_baterii = pojemnosc_baterii;
            this.zasieg = zasieg;
        }
        //metody
        public double ObliczZuzycie()
        {
            double zuzycie = pojemnosc_baterii / zasieg;
            return zuzycie;
        }
        public new string WyswietlDane()
        {
            return string.Format("{0} Koszt: {1} Pojemnosc baterii: {2} zasieg: {3}", base.WyswietlDane(), ObliczZuzycie(),pojemnosc_baterii,zasieg);
        }
    }
}
