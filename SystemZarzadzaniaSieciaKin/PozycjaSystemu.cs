using System;

namespace SystemZarzadzaniaSieciaKin
{
    public abstract class PozycjaSystemu : IObiektKinowy
    {
        private string _nazwa = string.Empty;
        private string _miasto = string.Empty;
        private decimal _cenaBazowa;

        public int Id { get; set; }

        public string Nazwa
        {
            get
            {
                return _nazwa;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nazwa nie może być pusta.");
                }
                _nazwa = value.Trim();
            }
        }

        public string Miasto
        {
            get
            {
                return _miasto;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Miasto nie może być puste.");
                }
                _miasto = value.Trim();
            }
        }

        public decimal CenaBazowa
        {
            get
            {
                return _cenaBazowa;
            }
            set
            {
                if (value < 0M)
                {
                    throw new ArgumentOutOfRangeException(nameof(CenaBazowa), "Cena nie może być ujemna.");
                }
                _cenaBazowa = value;
            }
        }

        public abstract string TypPozycji { get; }
        public abstract string Szczegoly { get; }

        protected PozycjaSystemu(string nazwa, string miasto, decimal cenaBazowa, int id = 0)
        {
            Id = id;
            Nazwa = nazwa;
            Miasto = miasto;
            CenaBazowa = cenaBazowa;
        }

        public virtual decimal ObliczCeneKoncowa()
        {
            return CenaBazowa;
        }

        public abstract string PobierzPodsumowanie();
    }
}