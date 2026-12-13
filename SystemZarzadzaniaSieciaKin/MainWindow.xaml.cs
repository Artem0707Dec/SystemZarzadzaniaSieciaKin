using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SystemZarzadzaniaSieciaKin
{
    public partial class MainWindow : Window
    {
        private readonly BazaDanych _baza = new BazaDanych();
        private readonly RejestrMiejsc _rejestrMiejsc = new RejestrMiejsc();
        private readonly List<PozycjaSystemu> _wszystkiePozycje = new List<PozycjaSystemu>();
        private readonly ObservableCollection<PozycjaSystemu> _widocznePozycje = new ObservableCollection<PozycjaSystemu>();
        private readonly DispatcherTimer _zegar;

        public MainWindow()
        {
            InitializeComponent();

            TabelaPozycji.ItemsSource = _widocznePozycje;

            try
            {
                _baza.Inicjalizuj();
                WczytajDaneStartowe();
                OdswiezListe();
            }
            catch (Exception blad)
            {
                MessageBox.Show($"Błąd inicjalizacji bazy danych:\n{blad.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            AktualizujCzas();
            _zegar = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(250)
            };
            _zegar.Tick += ZegarTick;
            _zegar.Start();
        }

        private void WczytajDaneStartowe()
        {
            _wszystkiePozycje.Clear();
            List<PozycjaSystemu> zBazy = _baza.WczytajWszystkie();

            if (zBazy.Count == 0)
            {
                Kino kino = new Kino("Helios Galeria", "Rzeszów", 24.00M, 8);
                SalaKinowa sala = new SalaKinowa("Helios Galeria", "Rzeszów", 24.00M, 3, 12, 16);
                Film film = new Film("Diuna: Część Druga", "Rzeszów", 24.00M, "Sci-Fi", 166);
                Seans seans = new Seans("Diuna: Część Druga", "Rzeszów", 24.00M, 3, FormatProjekcji.IMAX, "19:30");
                Klient klient = new Klient("Jan Kowalski", "Rzeszów", 0.00M, "jan.kowalski@example.com", "500100200");

                _baza.Dodaj(kino);
                _baza.Dodaj(sala);
                _baza.Dodaj(film);
                _baza.Dodaj(seans);
                _baza.Dodaj(klient);

                Rezerwacja rezerwacja = new Rezerwacja(
                    "Diuna: Część Druga",
                    "Rzeszów",
                    seans.ObliczCeneKoncowa(),
                    seans.Id,
                    "Jan Kowalski",
                    5,
                    12,
                    new TaryfaUlgowa(),
                    StatusRezerwacji.Oplacona);
                _baza.Dodaj(rezerwacja);

                zBazy = _baza.WczytajWszystkie();
            }

            _wszystkiePozycje.AddRange(zBazy);
            PrzebudujRejestrMiejsc();
        }

        private void PrzebudujRejestrMiejsc(int? pominRezerwacjeId = null)
        {
            _rejestrMiejsc.Wyczysc();

            foreach (Rezerwacja rezerwacja in _wszystkiePozycje.OfType<Rezerwacja>())
            {
                if (rezerwacja.Id == pominRezerwacjeId)
                {
                    continue;
                }

                if (rezerwacja.Status != StatusRezerwacji.Anulowana)
                {
                    _rejestrMiejsc[rezerwacja.SeansId, (int)rezerwacja.Rzad, (int)rezerwacja.Miejsce] = true;
                }
            }
        }

        private void OdswiezListe()
        {
            if (ListaFiltru == null)
            {
                return;
            }

            string filtr = ((ComboBoxItem)ListaFiltru.SelectedItem).Content.ToString() ?? "Wszystkie";
            _widocznePozycje.Clear();

            IEnumerable<PozycjaSystemu> wybrane = filtr == "Wszystkie"
                ? _wszystkiePozycje
                : _wszystkiePozycje.Where(p => p.TypPozycji == filtr);

            foreach (PozycjaSystemu pozycja in wybrane)
            {
                _widocznePozycje.Add(pozycja);
            }
        }

        private void AktualizujCzas()
        {
            TekstDataIGodzina.Text = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} | Liczba wpisów: {_wszystkiePozycje.Count}";
        }

        private void ResetujFormularz()
        {
            TabelaPozycji.SelectedItem = null;
            ListaTypow.IsEnabled = true;
            TekstNazwa.Text = string.Empty;
            TekstMiasto.Text = string.Empty;
            TekstCena.Text = string.Empty;
            TekstLiczbaSal.Text = string.Empty;
            TekstSalaNumer.Text = string.Empty;
            TekstSalaRzedy.Text = string.Empty;
            TekstSalaMiejsca.Text = string.Empty;
            TekstGatunek.Text = string.Empty;
            TekstCzasTrwania.Text = string.Empty;
            TekstNumerSali.Text = string.Empty;
            TekstGodzina.Text = string.Empty;
            TekstEmail.Text = string.Empty;
            TekstTelefon.Text = string.Empty;
            TekstSeansId.Text = string.Empty;
            TekstKlient.Text = string.Empty;
            TekstRzad.Text = string.Empty;
            TekstMiejsce.Text = string.Empty;
        }

        private void ZegarTick(object? sender, EventArgs e)
        {
            AktualizujCzas();
        }

        private void ZakonczProgram(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ZmianaFiltru(object sender, SelectionChangedEventArgs e)
        {
            OdswiezListe();
        }

        private void ZmianaTypu(object sender, SelectionChangedEventArgs e)
        {
            if (PanelKino == null || PanelSala == null || PanelFilm == null || PanelSeans == null || PanelKlient == null || PanelRezerwacja == null)
            {
                return;
            }

            if (ListaTypow.SelectedItem is not ComboBoxItem wybrany)
            {
                return;
            }

            string typ = wybrany.Content.ToString() ?? "Kino";
            PanelKino.Visibility = typ == "Kino" ? Visibility.Visible : Visibility.Collapsed;
            PanelSala.Visibility = typ == "Sala" ? Visibility.Visible : Visibility.Collapsed;
            PanelFilm.Visibility = typ == "Film" ? Visibility.Visible : Visibility.Collapsed;
            PanelSeans.Visibility = typ == "Seans" ? Visibility.Visible : Visibility.Collapsed;
            PanelKlient.Visibility = typ == "Klient" ? Visibility.Visible : Visibility.Collapsed;
            PanelRezerwacja.Visibility = typ == "Rezerwacja" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ZmianaZaznaczenia(object sender, SelectionChangedEventArgs e)
        {
            if (TabelaPozycji.SelectedItem is not PozycjaSystemu pozycja)
            {
                return;
            }

            ListaTypow.IsEnabled = false;
            TekstNazwa.Text = pozycja.Nazwa;
            TekstMiasto.Text = pozycja.Miasto;
            TekstCena.Text = pozycja.CenaBazowa.ToString(CultureInfo.CurrentCulture);

            if (pozycja is Kino kino)
            {
                ListaTypow.SelectedIndex = 0;
                TekstLiczbaSal.Text = kino.LiczbaSal.ToString();
            }
            else if (pozycja is SalaKinowa sala)
            {
                ListaTypow.SelectedIndex = 1;
                TekstSalaNumer.Text = sala.NumerSali.ToString();
                TekstSalaRzedy.Text = sala.LiczbaRzedow.ToString();
                TekstSalaMiejsca.Text = sala.LiczbaMiejsc.ToString();
            }
            else if (pozycja is Film film)
            {
                ListaTypow.SelectedIndex = 2;
                TekstGatunek.Text = film.Gatunek;
                TekstCzasTrwania.Text = film.CzasTrwaniaMin.ToString();
            }
            else if (pozycja is Seans seans)
            {
                ListaTypow.SelectedIndex = 3;
                TekstNumerSali.Text = seans.NumerSali.ToString();
                ListaFormatu.SelectedIndex = (int)seans.Format;
                TekstGodzina.Text = seans.GodzinaSeansu;
            }
            else if (pozycja is Klient klient)
            {
                ListaTypow.SelectedIndex = 4;
                TekstEmail.Text = klient.Email;
                TekstTelefon.Text = klient.Telefon;
            }
            else if (pozycja is Rezerwacja rezerwacja)
            {
                ListaTypow.SelectedIndex = 5;
                TekstSeansId.Text = rezerwacja.SeansId.ToString();
                TekstKlient.Text = rezerwacja.ImieNazwisko;
                TekstRzad.Text = rezerwacja.Rzad.ToString();
                TekstMiejsce.Text = rezerwacja.Miejsce.ToString();
                ListaTaryf.SelectedIndex = rezerwacja.Taryfa.Nazwa switch
                {
                    "Ulgowa" => 1,
                    "Rodzinna" => 2,
                    _ => 0
                };
                ListaStatusu.SelectedIndex = (int)rezerwacja.Status;
            }
        }

        private void DodajPozycje(object sender, RoutedEventArgs e)
        {
            try
            {
                string nazwa = TekstNazwa.Text.Trim();
                string miasto = TekstMiasto.Text.Trim();
                decimal cena = decimal.Parse(TekstCena.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture);
                string typ = ((ComboBoxItem)ListaTypow.SelectedItem).Content.ToString() ?? "Kino";

                PozycjaSystemu nowaPozycja;
                if (typ == "Kino")
                {
                    nowaPozycja = new Kino(nazwa, miasto, cena, uint.Parse(TekstLiczbaSal.Text.Trim()));
                }
                else if (typ == "Sala")
                {
                    nowaPozycja = new SalaKinowa(
                        nazwa,
                        miasto,
                        cena,
                        uint.Parse(TekstSalaNumer.Text.Trim()),
                        uint.Parse(TekstSalaRzedy.Text.Trim()),
                        uint.Parse(TekstSalaMiejsca.Text.Trim()));
                }
                else if (typ == "Film")
                {
                    nowaPozycja = new Film(nazwa, miasto, cena, TekstGatunek.Text.Trim(), uint.Parse(TekstCzasTrwania.Text.Trim()));
                }
                else if (typ == "Seans")
                {
                    FormatProjekcji format = Enum.Parse<FormatProjekcji>(((ComboBoxItem)ListaFormatu.SelectedItem).Content.ToString() ?? "Format2D");
                    nowaPozycja = new Seans(nazwa, miasto, cena, uint.Parse(TekstNumerSali.Text.Trim()), format, TekstGodzina.Text.Trim());
                }
                else if (typ == "Klient")
                {
                    nowaPozycja = new Klient(nazwa, miasto, cena, TekstEmail.Text.Trim(), TekstTelefon.Text.Trim());
                }
                else
                {
                    int seansId = int.Parse(TekstSeansId.Text.Trim());
                    uint rzad = uint.Parse(TekstRzad.Text.Trim());
                    uint miejsce = uint.Parse(TekstMiejsce.Text.Trim());
                    string nazwaTaryfy = ((ComboBoxItem)ListaTaryf.SelectedItem).Content.ToString() ?? "Normalna";
                    StatusRezerwacji status = Enum.Parse<StatusRezerwacji>(((ComboBoxItem)ListaStatusu.SelectedItem).Content.ToString() ?? "Oczekujaca");

                    if (status != StatusRezerwacji.Anulowana && _rejestrMiejsc[seansId, (int)rzad, (int)miejsce])
                    {
                        MessageBox.Show("Wybrane miejsce na tym seansie jest już zajęte.", "Blokada podwójnej rezerwacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    nowaPozycja = new Rezerwacja(nazwa, miasto, cena, seansId, TekstKlient.Text.Trim(), rzad, miejsce, TaryfaBiletowa.Utworz(nazwaTaryfy), status);
                }

                _baza.Dodaj(nowaPozycja);
                _wszystkiePozycje.Add(nowaPozycja);
                PrzebudujRejestrMiejsc();
                OdswiezListe();
                ResetujFormularz();
            }
            catch (Exception blad)
            {
                MessageBox.Show($"Niepoprawne dane:\n{blad.Message}", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EdytujPozycje(object sender, RoutedEventArgs e)
        {
            if (TabelaPozycji.SelectedItem is not PozycjaSystemu wybrana)
            {
                MessageBox.Show("Najpierw zaznacz wiersz w tabeli.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                if (wybrana is Rezerwacja sprawdzana)
                {
                    int nowySeansId = int.Parse(TekstSeansId.Text.Trim());
                    uint nowyRzad = uint.Parse(TekstRzad.Text.Trim());
                    uint noweMiejsce = uint.Parse(TekstMiejsce.Text.Trim());
                    StatusRezerwacji nowyStatus = Enum.Parse<StatusRezerwacji>(((ComboBoxItem)ListaStatusu.SelectedItem).Content.ToString() ?? "Oczekujaca");

                    PrzebudujRejestrMiejsc(sprawdzana.Id);
                    if (nowyStatus != StatusRezerwacji.Anulowana && _rejestrMiejsc[nowySeansId, (int)nowyRzad, (int)noweMiejsce])
                    {
                        PrzebudujRejestrMiejsc();
                        MessageBox.Show("Wybrane miejsce na tym seansie jest już zajęte.", "Blokada podwójnej rezerwacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                wybrana.Nazwa = TekstNazwa.Text.Trim();
                wybrana.Miasto = TekstMiasto.Text.Trim();
                wybrana.CenaBazowa = decimal.Parse(TekstCena.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture);

                if (wybrana is Kino kino)
                {
                    kino.LiczbaSal = uint.Parse(TekstLiczbaSal.Text.Trim());
                }
                else if (wybrana is SalaKinowa sala)
                {
                    sala.NumerSali = uint.Parse(TekstSalaNumer.Text.Trim());
                    sala.LiczbaRzedow = uint.Parse(TekstSalaRzedy.Text.Trim());
                    sala.LiczbaMiejsc = uint.Parse(TekstSalaMiejsca.Text.Trim());
                }
                else if (wybrana is Film film)
                {
                    film.Gatunek = TekstGatunek.Text.Trim();
                    film.CzasTrwaniaMin = uint.Parse(TekstCzasTrwania.Text.Trim());
                }
                else if (wybrana is Seans seans)
                {
                    seans.NumerSali = uint.Parse(TekstNumerSali.Text.Trim());
                    seans.Format = Enum.Parse<FormatProjekcji>(((ComboBoxItem)ListaFormatu.SelectedItem).Content.ToString() ?? "Format2D");
                    seans.GodzinaSeansu = TekstGodzina.Text.Trim();
                }
                else if (wybrana is Klient klient)
                {
                    klient.Email = TekstEmail.Text.Trim();
                    klient.Telefon = TekstTelefon.Text.Trim();
                }
                else if (wybrana is Rezerwacja rezerwacja)
                {
                    rezerwacja.SeansId = int.Parse(TekstSeansId.Text.Trim());
                    rezerwacja.ImieNazwisko = TekstKlient.Text.Trim();
                    rezerwacja.Rzad = uint.Parse(TekstRzad.Text.Trim());
                    rezerwacja.Miejsce = uint.Parse(TekstMiejsce.Text.Trim());
                    string nazwaTaryfy = ((ComboBoxItem)ListaTaryf.SelectedItem).Content.ToString() ?? "Normalna";
                    rezerwacja.Taryfa = TaryfaBiletowa.Utworz(nazwaTaryfy);
                    rezerwacja.Status = Enum.Parse<StatusRezerwacji>(((ComboBoxItem)ListaStatusu.SelectedItem).Content.ToString() ?? "Oczekujaca");
                }

                _baza.Zaktualizuj(wybrana);
                PrzebudujRejestrMiejsc();
                TabelaPozycji.Items.Refresh();
                ResetujFormularz();
            }
            catch (Exception blad)
            {
                PrzebudujRejestrMiejsc();
                MessageBox.Show($"Błąd podczas zapisu zmian:\n{blad.Message}", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void UsunPozycje(object sender, RoutedEventArgs e)
        {
            if (TabelaPozycji.SelectedItem is not PozycjaSystemu wybrana)
            {
                MessageBox.Show("Najpierw zaznacz wiersz w tabeli.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _baza.Usun(wybrana.Id);
            _wszystkiePozycje.Remove(wybrana);
            PrzebudujRejestrMiejsc();
            OdswiezListe();
            ResetujFormularz();
        }

        private void PokazPodsumowanie(object sender, RoutedEventArgs e)
        {
            if (TabelaPozycji.SelectedItem is IObiektKinowy obiekt)
            {
                MessageBox.Show(obiekt.PobierzPodsumowanie(), "Podsumowanie", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void WyczyscFormularz(object sender, RoutedEventArgs e)
        {
            ResetujFormularz();
        }
    }
}