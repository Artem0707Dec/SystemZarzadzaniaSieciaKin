using System;

namespace SystemZarzadzaniaSieciaKin
{
    public class Film : PozycjaSystemu
    {
        private string _gatunek = string.Empty;
        private uint _czasTrwaniaMin;

        public string Gatunek
        {
            get => _gatunek;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Gatunek filmu nie może być pusty.");
                }
                _gatunek = value.Trim();
            }
        }

        public uint CzasTrwaniaMin
        {
            get => _czasTrwaniaMin;
            set
            {
                if (value == 0 || value > 600)
                {
                    throw new ArgumentOutOfRangeException(nameof(CzasTrwaniaMin), "Czas trwania musi mieścić się w zakresie 1–600 min.");
                }
                _czasTrwaniaMin = value;
            }
        }

        public override string TypPozycji => "Film";

        public override string Szczegoly => $"Gatunek: {Gatunek}, czas: {CzasTrwaniaMin} min";

        public Film(string nazwa, string miasto, decimal cenaBazowa, string gatunek, uint czasTrwaniaMin, int id = 0)
            : base(nazwa, miasto, cenaBazowa, id)
        {
            Gatunek = gatunek;
            CzasTrwaniaMin = czasTrwaniaMin;
        }

        public override string PobierzPodsumowanie()
        {
            return $"Film {Nazwa} ({Gatunek}), czas trwania: {CzasTrwaniaMin} min";
        }
    }
}