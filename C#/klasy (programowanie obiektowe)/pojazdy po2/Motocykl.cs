using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pojazdy_po2
{
    internal class Motocykl : Pojazd
    {
        //pola
        public string typ { set; get; }

        public double pojemnosc { set; get; }

        //konstruktor
        public Motocykl(string marka, string model, int rok, int vmax, string typ, double pojemnosc) : base(marka, model, rok, vmax)
        {
            this.typ = typ;
            this.pojemnosc = pojemnosc;
        }
        //metody
        public new string  WyswietlDane()
        {
            return string.Format("marka: {0} model: {1} typ: {2} pojemnosc: {3}", base.marka, base.model, typ, pojemnosc);
        }
    }
}
