using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pojazdy_po2
{
    internal class Samochod : Pojazd
    {
        //pola
        public int liczba_miejsc { set; get; }
        public string rodzaj_paliwa { set; get; }
        public int spalanie { set; get; }

        public int dystans { set; get; }
        //konstruktor
        public Samochod(string marka, string model, int rok, int vmax, int liczba_miejsc, string rodzaj_paliwa, int spalanie, int dystans) : base(marka,model,rok,vmax)
        {
            this.liczba_miejsc = liczba_miejsc;
            this.rodzaj_paliwa = rodzaj_paliwa;
            this.spalanie = spalanie;
            this.dystans = dystans;
        }
        //metody
        public double ObliczKoszt() { 
        double koszt = (spalanie * dystans * 6.03 * spalanie)/100;
            return koszt;
        }
        public new string WyswietlDane()
        {
            return string.Format("{0} Liczba miejsc: {1} rodzaj paliwa: {2} spalanie: {3} dystans: {4} Koszt: {5}",base.WyswietlDane(),liczba_miejsc,rodzaj_paliwa,spalanie,dystans, ObliczKoszt());
        }
    }
}
