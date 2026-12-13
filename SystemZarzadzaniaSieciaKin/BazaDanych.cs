using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace SystemZarzadzaniaSieciaKin
{
    public class BazaDanych
    {
        private readonly string _connectionString;

        public BazaDanych(string sciezkaPliku = "siec_kin.db")
        {
            _connectionString = $"Data Source={sciezkaPliku}";
        }

        public void Inicjalizuj()
        {
            using SqliteConnection polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();

            using SqliteCommand polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = @"
                CREATE TABLE IF NOT EXISTS Pozycje (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Typ_Pozycji TEXT NOT NULL,
                    Nazwa TEXT NOT NULL,
                    Miasto TEXT NOT NULL,
                    Cena_Bazowa REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Kina (
                    Pozycja_Id INTEGER PRIMARY KEY,
                    Liczba_Sal INTEGER NOT NULL,
                    FOREIGN KEY (Pozycja_Id) REFERENCES Pozycje (Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Sale (
                    Pozycja_Id INTEGER PRIMARY KEY,
                    Numer_Sali INTEGER NOT NULL,
                    Liczba_Rzedow INTEGER NOT NULL,
                    Liczba_Miejsc INTEGER NOT NULL,
                    FOREIGN KEY (Pozycja_Id) REFERENCES Pozycje (Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Filmy (
                    Pozycja_Id INTEGER PRIMARY KEY,
                    Gatunek TEXT NOT NULL,
                    Czas_Trwania_Min INTEGER NOT NULL,
                    FOREIGN KEY (Pozycja_Id) REFERENCES Pozycje (Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Seanse (
                    Pozycja_Id INTEGER PRIMARY KEY,
                    Numer_Sali INTEGER NOT NULL,
                    Format_Projekcji TEXT NOT NULL,
                    Godzina_Seansu TEXT NOT NULL,
                    FOREIGN KEY (Pozycja_Id) REFERENCES Pozycje (Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Klienci (
                    Pozycja_Id INTEGER PRIMARY KEY,
                    Email TEXT NOT NULL,
                    Telefon TEXT NOT NULL,
                    FOREIGN KEY (Pozycja_Id) REFERENCES Pozycje (Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Rezerwacje (
                    Pozycja_Id INTEGER PRIMARY KEY,
                    Seans_Id INTEGER NOT NULL,
                    Imie_Nazwisko TEXT NOT NULL,
                    Rzad INTEGER NOT NULL,
                    Miejsce INTEGER NOT NULL,
                    Taryfa TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    FOREIGN KEY (Pozycja_Id) REFERENCES Pozycje (Id) ON DELETE CASCADE
                );";
            polecenie.ExecuteNonQuery();
        }

        public List<PozycjaSystemu> WczytajWszystkie()
        {
            List<PozycjaSystemu> wynik = new List<PozycjaSystemu>();

            using SqliteConnection polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();

            using SqliteCommand zapytanie = polaczenie.CreateCommand();
            zapytanie.CommandText = @"
                SELECT
                    p.Id,
                    p.Typ_Pozycji,
                    p.Nazwa,
                    p.Miasto,
                    p.Cena_Bazowa,
                    k.Liczba_Sal,
                    sa.Numer_Sali,
                    sa.Liczba_Rzedow,
                    sa.Liczba_Miejsc,
                    f.Gatunek,
                    f.Czas_Trwania_Min,
                    s.Numer_Sali,
                    s.Format_Projekcji,
                    s.Godzina_Seansu,
                    kl.Email,
                    kl.Telefon,
                    r.Seans_Id,
                    r.Imie_Nazwisko,
                    r.Rzad,
                    r.Miejsce,
                    r.Taryfa,
                    r.Status
                FROM Pozycje p
                LEFT JOIN Kina k ON p.Id = k.Pozycja_Id
                LEFT JOIN Sale sa ON p.Id = sa.Pozycja_Id
                LEFT JOIN Filmy f ON p.Id = f.Pozycja_Id
                LEFT JOIN Seanse s ON p.Id = s.Pozycja_Id
                LEFT JOIN Klienci kl ON p.Id = kl.Pozycja_Id
                LEFT JOIN Rezerwacje r ON p.Id = r.Pozycja_Id
                ORDER BY p.Id;";

            using SqliteDataReader czytnik = zapytanie.ExecuteReader();
            while (czytnik.Read())
            {
                int id = czytnik.GetInt32(0);
                string typ = czytnik.GetString(1);
                string nazwa = czytnik.GetString(2);
                string miasto = czytnik.GetString(3);
                decimal cena = czytnik.GetDecimal(4);

                if (typ == "Kino" && !czytnik.IsDBNull(5))
                {
                    wynik.Add(new Kino(nazwa, miasto, cena, (uint)czytnik.GetInt64(5), id));
                }
                else if (typ == "Sala" && !czytnik.IsDBNull(6))
                {
                    wynik.Add(new SalaKinowa(nazwa, miasto, cena, (uint)czytnik.GetInt64(6), (uint)czytnik.GetInt64(7), (uint)czytnik.GetInt64(8), id));
                }
                else if (typ == "Film" && !czytnik.IsDBNull(9))
                {
                    wynik.Add(new Film(nazwa, miasto, cena, czytnik.GetString(9), (uint)czytnik.GetInt64(10), id));
                }
                else if (typ == "Seans" && !czytnik.IsDBNull(11))
                {
                    FormatProjekcji format = Enum.Parse<FormatProjekcji>(czytnik.GetString(12));
                    wynik.Add(new Seans(nazwa, miasto, cena, (uint)czytnik.GetInt64(11), format, czytnik.GetString(13), id));
                }
                else if (typ == "Klient" && !czytnik.IsDBNull(14))
                {
                    wynik.Add(new Klient(nazwa, miasto, cena, czytnik.GetString(14), czytnik.GetString(15), id));
                }
                else if (typ == "Rezerwacja" && !czytnik.IsDBNull(16))
                {
                    TaryfaBiletowa taryfa = TaryfaBiletowa.Utworz(czytnik.GetString(20));
                    StatusRezerwacji status = Enum.Parse<StatusRezerwacji>(czytnik.GetString(21));
                    wynik.Add(new Rezerwacja(
                        nazwa,
                        miasto,
                        cena,
                        czytnik.GetInt32(16),
                        czytnik.GetString(17),
                        (uint)czytnik.GetInt64(18),
                        (uint)czytnik.GetInt64(19),
                        taryfa,
                        status,
                        id));
                }
            }

            return wynik;
        }

        public void Dodaj(PozycjaSystemu pozycja)
        {
            using SqliteConnection polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();

            using SqliteTransaction transakcja = polaczenie.BeginTransaction();

            using (SqliteCommand polecenieGlowne = polaczenie.CreateCommand())
            {
                polecenieGlowne.Transaction = transakcja;
                polecenieGlowne.CommandText = @"
                    INSERT INTO Pozycje (Typ_Pozycji, Nazwa, Miasto, Cena_Bazowa)
                    VALUES (@Typ, @Nazwa, @Miasto, @Cena);
                    SELECT last_insert_rowid();";
                polecenieGlowne.Parameters.AddWithValue("@Typ", pozycja.TypPozycji);
                polecenieGlowne.Parameters.AddWithValue("@Nazwa", pozycja.Nazwa);
                polecenieGlowne.Parameters.AddWithValue("@Miasto", pozycja.Miasto);
                polecenieGlowne.Parameters.AddWithValue("@Cena", pozycja.CenaBazowa);
                pozycja.Id = (int)(long)(polecenieGlowne.ExecuteScalar() ?? 0L);
            }

            using (SqliteCommand polecenieSzczegoly = polaczenie.CreateCommand())
            {
                polecenieSzczegoly.Transaction = transakcja;
                polecenieSzczegoly.Parameters.AddWithValue("@PozycjaId", pozycja.Id);

                if (pozycja is Kino kino)
                {
                    polecenieSzczegoly.CommandText = "INSERT INTO Kina (Pozycja_Id, Liczba_Sal) VALUES (@PozycjaId, @LiczbaSal);";
                    polecenieSzczegoly.Parameters.AddWithValue("@LiczbaSal", kino.LiczbaSal);
                }
                else if (pozycja is SalaKinowa sala)
                {
                    polecenieSzczegoly.CommandText = @"
                        INSERT INTO Sale (Pozycja_Id, Numer_Sali, Liczba_Rzedow, Liczba_Miejsc)
                        VALUES (@PozycjaId, @NumerSali, @Rzedy, @Miejsca);";
                    polecenieSzczegoly.Parameters.AddWithValue("@NumerSali", sala.NumerSali);
                    polecenieSzczegoly.Parameters.AddWithValue("@Rzedy", sala.LiczbaRzedow);
                    polecenieSzczegoly.Parameters.AddWithValue("@Miejsca", sala.LiczbaMiejsc);
                }
                else if (pozycja is Film film)
                {
                    polecenieSzczegoly.CommandText = @"
                        INSERT INTO Filmy (Pozycja_Id, Gatunek, Czas_Trwania_Min)
                        VALUES (@PozycjaId, @Gatunek, @Czas);";
                    polecenieSzczegoly.Parameters.AddWithValue("@Gatunek", film.Gatunek);
                    polecenieSzczegoly.Parameters.AddWithValue("@Czas", film.CzasTrwaniaMin);
                }
                else if (pozycja is Seans seans)
                {
                    polecenieSzczegoly.CommandText = @"
                        INSERT INTO Seanse (Pozycja_Id, Numer_Sali, Format_Projekcji, Godzina_Seansu)
                        VALUES (@PozycjaId, @NumerSali, @Format, @Godzina);";
                    polecenieSzczegoly.Parameters.AddWithValue("@NumerSali", seans.NumerSali);
                    polecenieSzczegoly.Parameters.AddWithValue("@Format", seans.Format.ToString());
                    polecenieSzczegoly.Parameters.AddWithValue("@Godzina", seans.GodzinaSeansu);
                }
                else if (pozycja is Klient klient)
                {
                    polecenieSzczegoly.CommandText = @"
                        INSERT INTO Klienci (Pozycja_Id, Email, Telefon)
                        VALUES (@PozycjaId, @Email, @Telefon);";
                    polecenieSzczegoly.Parameters.AddWithValue("@Email", klient.Email);
                    polecenieSzczegoly.Parameters.AddWithValue("@Telefon", klient.Telefon);
                }
                else if (pozycja is Rezerwacja rezerwacja)
                {
                    polecenieSzczegoly.CommandText = @"
                        INSERT INTO Rezerwacje (Pozycja_Id, Seans_Id, Imie_Nazwisko, Rzad, Miejsce, Taryfa, Status)
                        VALUES (@PozycjaId, @SeansId, @Klient, @Rzad, @Miejsce, @Taryfa, @Status);";
                    polecenieSzczegoly.Parameters.AddWithValue("@SeansId", rezerwacja.SeansId);
                    polecenieSzczegoly.Parameters.AddWithValue("@Klient", rezerwacja.ImieNazwisko);
                    polecenieSzczegoly.Parameters.AddWithValue("@Rzad", rezerwacja.Rzad);
                    polecenieSzczegoly.Parameters.AddWithValue("@Miejsce", rezerwacja.Miejsce);
                    polecenieSzczegoly.Parameters.AddWithValue("@Taryfa", rezerwacja.Taryfa.Nazwa);
                    polecenieSzczegoly.Parameters.AddWithValue("@Status", rezerwacja.Status.ToString());
                }

                polecenieSzczegoly.ExecuteNonQuery();
            }

            transakcja.Commit();
        }

        public void Zaktualizuj(PozycjaSystemu pozycja)
        {
            using SqliteConnection polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();

            using SqliteTransaction transakcja = polaczenie.BeginTransaction();

            using (SqliteCommand polecenieGlowne = polaczenie.CreateCommand())
            {
                polecenieGlowne.Transaction = transakcja;
                polecenieGlowne.CommandText = @"
                    UPDATE Pozycje
                    SET Nazwa = @Nazwa, Miasto = @Miasto, Cena_Bazowa = @Cena
                    WHERE Id = @Id;";
                polecenieGlowne.Parameters.AddWithValue("@Id", pozycja.Id);
                polecenieGlowne.Parameters.AddWithValue("@Nazwa", pozycja.Nazwa);
                polecenieGlowne.Parameters.AddWithValue("@Miasto", pozycja.Miasto);
                polecenieGlowne.Parameters.AddWithValue("@Cena", pozycja.CenaBazowa);
                polecenieGlowne.ExecuteNonQuery();
            }

            using (SqliteCommand polecenieSzczegoly = polaczenie.CreateCommand())
            {
                polecenieSzczegoly.Transaction = transakcja;
                polecenieSzczegoly.Parameters.AddWithValue("@PozycjaId", pozycja.Id);

                if (pozycja is Kino kino)
                {
                    polecenieSzczegoly.CommandText = "UPDATE Kina SET Liczba_Sal = @LiczbaSal WHERE Pozycja_Id = @PozycjaId;";
                    polecenieSzczegoly.Parameters.AddWithValue("@LiczbaSal", kino.LiczbaSal);
                }
                else if (pozycja is SalaKinowa sala)
                {
                    polecenieSzczegoly.CommandText = @"
                        UPDATE Sale
                        SET Numer_Sali = @NumerSali, Liczba_Rzedow = @Rzedy, Liczba_Miejsc = @Miejsca
                        WHERE Pozycja_Id = @PozycjaId;";
                    polecenieSzczegoly.Parameters.AddWithValue("@NumerSali", sala.NumerSali);
                    polecenieSzczegoly.Parameters.AddWithValue("@Rzedy", sala.LiczbaRzedow);
                    polecenieSzczegoly.Parameters.AddWithValue("@Miejsca", sala.LiczbaMiejsc);
                }
                else if (pozycja is Film film)
                {
                    polecenieSzczegoly.CommandText = @"
                        UPDATE Filmy
                        SET Gatunek = @Gatunek, Czas_Trwania_Min = @Czas
                        WHERE Pozycja_Id = @PozycjaId;";
                    polecenieSzczegoly.Parameters.AddWithValue("@Gatunek", film.Gatunek);
                    polecenieSzczegoly.Parameters.AddWithValue("@Czas", film.CzasTrwaniaMin);
                }
                else if (pozycja is Seans seans)
                {
                    polecenieSzczegoly.CommandText = @"
                        UPDATE Seanse
                        SET Numer_Sali = @NumerSali, Format_Projekcji = @Format, Godzina_Seansu = @Godzina
                        WHERE Pozycja_Id = @PozycjaId;";
                    polecenieSzczegoly.Parameters.AddWithValue("@NumerSali", seans.NumerSali);
                    polecenieSzczegoly.Parameters.AddWithValue("@Format", seans.Format.ToString());
                    polecenieSzczegoly.Parameters.AddWithValue("@Godzina", seans.GodzinaSeansu);
                }
                else if (pozycja is Klient klient)
                {
                    polecenieSzczegoly.CommandText = @"
                        UPDATE Klienci
                        SET Email = @Email, Telefon = @Telefon
                        WHERE Pozycja_Id = @PozycjaId;";
                    polecenieSzczegoly.Parameters.AddWithValue("@Email", klient.Email);
                    polecenieSzczegoly.Parameters.AddWithValue("@Telefon", klient.Telefon);
                }
                else if (pozycja is Rezerwacja rezerwacja)
                {
                    polecenieSzczegoly.CommandText = @"
                        UPDATE Rezerwacje
                        SET Seans_Id = @SeansId, Imie_Nazwisko = @Klient, Rzad = @Rzad, Miejsce = @Miejsce, Taryfa = @Taryfa, Status = @Status
                        WHERE Pozycja_Id = @PozycjaId;";
                    polecenieSzczegoly.Parameters.AddWithValue("@SeansId", rezerwacja.SeansId);
                    polecenieSzczegoly.Parameters.AddWithValue("@Klient", rezerwacja.ImieNazwisko);
                    polecenieSzczegoly.Parameters.AddWithValue("@Rzad", rezerwacja.Rzad);
                    polecenieSzczegoly.Parameters.AddWithValue("@Miejsce", rezerwacja.Miejsce);
                    polecenieSzczegoly.Parameters.AddWithValue("@Taryfa", rezerwacja.Taryfa.Nazwa);
                    polecenieSzczegoly.Parameters.AddWithValue("@Status", rezerwacja.Status.ToString());
                }

                polecenieSzczegoly.ExecuteNonQuery();
            }

            transakcja.Commit();
        }

        public void Usun(int id)
        {
            using SqliteConnection polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();

            using SqliteCommand polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = "DELETE FROM Pozycje WHERE Id = @Id;";
            polecenie.Parameters.AddWithValue("@Id", id);
            polecenie.ExecuteNonQuery();
        }
    }
}