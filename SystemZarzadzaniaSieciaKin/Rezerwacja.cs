using System;

namespace SystemZarzadzaniaSieciaKin
{
    public class Rezerwacja : PozycjaSystemu
    {
        private int _seansId;
        private string _imieNazwisko = string.Empty;
        private uint _rzad;
        private uint _miejsce;
        private TaryfaBiletowa _taryfa = new TaryfaNormalna();

        public int SeansId
        {
            get => _seansId;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(SeansId), "Identyfikator seansu musi być dodatni.");
                }
                _seansId = value;
            }
        }

        public string ImieNazwisko
        {
            get => _imieNazwisko;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Dane klienta nie mogą być puste.");
                }
                _imieNazwisko = value.Trim();
            }
        }

        public uint Rzad
        {
            get => _rzad;
            set
            {
                if (value == 0 || value > 20)
                {
                    throw new ArgumentOutOfRangeException(nameof(Rzad), "Rząd musi mieścić się w przedziale 1–20.");
                }
                _rzad = value;
            }
        }

        public uint Miejsce
        {
            get => _miejsce;
            set
            {
                if (value == 0 || value > 30)
                {
                    throw new ArgumentOutOfRangeException(nameof(Miejsce), "Miejsce musi mieścić się w przedziale 1–30.");
                }
                _miejsce = value;
            }
        }

        public TaryfaBiletowa Taryfa
        {
            get => _taryfa;
            set => _taryfa = value ?? new TaryfaNormalna();
        }

        public StatusRezerwacji Status { get; set; }

        public override string TypPozycji => "Rezerwacja";

        public override string Szczegoly => $"Seans #{SeansId}, {ImieNazwisko}, rząd {Rzad}, miejsce {Miejsce}, {Taryfa.Nazwa} ({ObliczCeneKoncowa():F2} zł), {Status}";

        public Rezerwacja(
            string nazwa,
            string miasto,
            decimal cenaBazowa,
            int seansId,
            string imieNazwisko,
            uint rzad,
            uint miejsce,
            TaryfaBiletowa taryfa,
            StatusRezerwacji status,
            int id = 0)
            : base(nazwa, miasto, cenaBazowa, id)
        {
            SeansId = seansId;
            ImieNazwisko = imieNazwisko;
            Rzad = rzad;
            Miejsce = miejsce;
            Taryfa = taryfa;
            Status = status;
        }

        public override decimal ObliczCeneKoncowa()
        {
            return Taryfa.PrzeliczCene(CenaBazowa);
        }

        public override string PobierzPodsumowanie()
        {
            return $"Rezerwacja na seans #{SeansId} ({Nazwa}): {ImieNazwisko}, rząd {Rzad}, miejsce {Miejsce}, taryfa {Taryfa.Nazwa}, cena: {ObliczCeneKoncowa():F2} zł, status: {Status}";
        }
    }
}