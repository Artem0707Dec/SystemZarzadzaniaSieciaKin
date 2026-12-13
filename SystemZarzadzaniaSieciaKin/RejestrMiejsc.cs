using System;
using System.Collections.Generic;

namespace SystemZarzadzaniaSieciaKin
{
    public class RejestrMiejsc
    {
        private readonly Dictionary<int, bool[,]> _saleSeansow = new Dictionary<int, bool[,]>();

        public int LiczbaRzedow { get; }
        public int LiczbaMiejscWRzedzie { get; }

        public RejestrMiejsc(int liczbaRzedow = 20, int liczbaMiejscWRzedzie = 30)
        {
            LiczbaRzedow = liczbaRzedow;
            LiczbaMiejscWRzedzie = liczbaMiejscWRzedzie;
        }

        public bool this[int seansId, int rzad, int miejsce]
        {
            get
            {
                SprawdzZakres(rzad, miejsce);
                if (!_saleSeansow.TryGetValue(seansId, out bool[,]? siatka))
                {
                    return false;
                }
                return siatka[rzad - 1, miejsce - 1];
            }
            set
            {
                SprawdzZakres(rzad, miejsce);
                if (!_saleSeansow.TryGetValue(seansId, out bool[,]? siatka))
                {
                    siatka = new bool[LiczbaRzedow, LiczbaMiejscWRzedzie];
                    _saleSeansow[seansId] = siatka;
                }
                siatka[rzad - 1, miejsce - 1] = value;
            }
        }

        public void Wyczysc()
        {
            _saleSeansow.Clear();
        }

        private void SprawdzZakres(int rzad, int miejsce)
        {
            if (rzad < 1 || rzad > LiczbaRzedow || miejsce < 1 || miejsce > LiczbaMiejscWRzedzie)
            {
                throw new IndexOutOfRangeException("Współrzędne miejsca wykraczają poza rozmiar sali.");
            }
        }
    }
}