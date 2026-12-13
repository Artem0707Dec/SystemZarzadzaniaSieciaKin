using System;

namespace SystemZarzadzaniaSieciaKin
{
    public class SalaKinowa : PozycjaSystemu
    {
        private uint _numerSali;
        private uint _liczbaRzedow;
        private uint _liczbaMiejsc;

        public uint NumerSali
        {
            get => _numerSali;
            set
            {
                if (value == 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(NumerSali), "Numer sali musi być dodatni.");
                }
                _numerSali = value;
            }
        }

        public uint LiczbaRzedow
        {
            get => _liczbaRzedow;
            set
            {
                if (value == 0 || value > 20)
                {
                    throw new ArgumentOutOfRangeException(nameof(LiczbaRzedow), "Liczba rzędów musi mieścić się w zakresie 1–20.");
                }
                _liczbaRzedow = value;
            }
        }

        public uint LiczbaMiejsc
        {
            get => _liczbaMiejsc;
            set
            {
                if (value == 0 || value > 30)
                {
                    throw new ArgumentOutOfRangeException(nameof(LiczbaMiejsc), "Liczba miejsc w rzędzie musi mieścić się w zakresie 1–30.");
                }
                _liczbaMiejsc = value;
            }
        }

        public override string TypPozycji => "Sala";

        public override string Szczegoly => $"Sala {NumerSali}, układ {LiczbaRzedow}x{LiczbaMiejsc} ({LiczbaRzedow * LiczbaMiejsc} miejsc)";

        public SalaKinowa(string nazwa, string miasto, decimal cenaBazowa, uint numerSali, uint liczbaRzedow, uint liczbaMiejsc, int id = 0)
            : base(nazwa, miasto, cenaBazowa, id)
        {
            NumerSali = numerSali;
            LiczbaRzedow = liczbaRzedow;
            LiczbaMiejsc = liczbaMiejsc;
        }

        public override string PobierzPodsumowanie()
        {
            return $"Sala {NumerSali} w kinie {Nazwa} ({Miasto}), pojemność: {LiczbaRzedow * LiczbaMiejsc} miejsc";
        }
    }
}