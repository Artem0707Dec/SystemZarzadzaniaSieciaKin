using System;

namespace SystemZarzadzaniaSieciaKin
{
    public class Klient : PozycjaSystemu
    {
        private string _email = string.Empty;
        private string _telefon = string.Empty;

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                {
                    throw new ArgumentException("Podaj poprawny adres e-mail.");
                }
                _email = value.Trim();
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Numer telefonu nie może być pusty.");
                }
                _telefon = value.Trim();
            }
        }

        public override string TypPozycji => "Klient";

        public override string Szczegoly => $"{Email}, tel. {Telefon}";

        public Klient(string nazwa, string miasto, decimal cenaBazowa, string email, string telefon, int id = 0)
            : base(nazwa, miasto, cenaBazowa, id)
        {
            Email = email;
            Telefon = telefon;
        }

        public override string PobierzPodsumowanie()
        {
            return $"Klient {Nazwa} ({Miasto}), e-mail: {Email}, tel.: {Telefon}";
        }
    }
}