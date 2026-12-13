using System;

namespace SystemZarzadzaniaSieciaKin
{
    public class Seans : PozycjaSystemu
    {
        private uint _numerSali;
        private string _godzinaSeansu = string.Empty;

        public uint NumerSali
        {
            get
            {
                return _numerSali;
            }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(NumerSali), "Numer sali musi być większy od zera.");
                }
                _numerSali = value;
            }
        }

        public FormatProjekcji Format { get; set; }

        public string GodzinaSeansu
        {
            get
            {
                return _godzinaSeansu;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Godzina seansu nie może być pusta.");
                }
                _godzinaSeansu = value.Trim();
            }
        }

        public override string TypPozycji
        {
            get
            {
                return "Seans";
            }
        }

        public override string Szczegoly
        {
            get
            {
                return $"Sala {NumerSali}, {Format}, godz. {GodzinaSeansu}, cena: {ObliczCeneKoncowa():F2} zł";
            }
        }

        public Seans(
            string nazwa,
            string miasto,
            decimal cenaBazowa,
            uint numerSali,
            FormatProjekcji format,
            string godzinaSeansu,
            int id = 0)
            : base(nazwa, miasto, cenaBazowa, id)
        {
            NumerSali = numerSali;
            Format = format;
            GodzinaSeansu = godzinaSeansu;
        }

        public override decimal ObliczCeneKoncowa()
        {
            return Format switch
            {
                FormatProjekcji.Format3D => CenaBazowa + 6.00M,
                FormatProjekcji.IMAX => CenaBazowa + 12.00M,
                _ => CenaBazowa
            };
        }

        public override string PobierzPodsumowanie()
        {
            return $"Seans {Nazwa} ({Miasto}), sala {NumerSali}, {Format}, {GodzinaSeansu}, cena: {ObliczCeneKoncowa():F2} zł";
        }
    }
}