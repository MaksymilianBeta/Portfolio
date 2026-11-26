using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pojazdy_po2
{
    internal class Pojazd
    {
        //pola
        public string marka { set; get; }
        public string model { set; get; }

        public int rok  { set; get; }

        public int vmax { set; get; }
        //konstruktor
        public Pojazd(string marka, string model, int rok, int vmax) {
        this.marka = marka;
        this.model = model;
        this.rok = rok;
        this.vmax = vmax;
        }
        //metody
        public string WyswietlDane() {
            return string.Format("marka: {0} model: {1} rok: {2} vmax: {3}",marka,model,rok,vmax);
        }
        public int obliczWiek() { 
            return DateTime.Now.Year - rok;
        }
    }
}
