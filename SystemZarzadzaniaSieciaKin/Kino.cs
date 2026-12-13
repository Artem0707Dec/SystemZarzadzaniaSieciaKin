using System;

namespace SystemZarzadzaniaSieciaKin
{
    public class Kino : PozycjaSystemu
    {
        private uint _liczbaSal;

        public uint LiczbaSal
        {
            get
            {
                return _liczbaSal;
            }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(LiczbaSal), "Liczba sal musi być większa od zera.");
                }
                _liczbaSal = value;
            }
        }

        public override string TypPozycji
        {
            get
            {
                return "Kino";
            }
        }

        public override string Szczegoly
        {
            get
            {
                return $"Liczba sal: {LiczbaSal}";
            }
        }

        public Kino(string nazwa, string miasto, decimal cenaBazowa, uint liczbaSal, int id = 0)
            : base(nazwa, miasto, cenaBazowa, id)
        {
            LiczbaSal = liczbaSal;
        }

        public override string PobierzPodsumowanie()
        {
            return $"Kino {Nazwa} ({Miasto}), sale: {LiczbaSal}, bilet bazowy: {CenaBazowa:F2} zł";
        }
    }
}