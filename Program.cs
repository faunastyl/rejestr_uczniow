// aplikację konsolową w języku C#, która zarządza listą uczniów.
// Dane są przechowywane w tablicy obiektów klasy Uczen,
// a przy wyjściu zapisywane do pliku tekstowego

using System;
using System.IO;

namespace RejestrUczniow
{
    class Uczen
    {
        public string Imie;
        public string Nazwisko;
        public int[] Oceny;

        // Obliczenie średniej ocen ucznia
        public double ObliczSrednia()
        {
            double suma = 0;

            for (int i = 0; i < Oceny.Length; i++)
            {
                suma += Oceny[i];
            }

            return suma / Oceny.Length;
        }
    }

    class Program
    {
        // Tablica uczniów
        static Uczen[] uczniowie = new Uczen[100];

        // Liczba zapisanych uczniów
        static int liczbaUczniow = 0;

        // Nazwa pliku z danymi
        static string nazwaPliku = "dane.txt";

        static void Main(string[] args)
        {
            string wybor;

            do
            {
                Console.WriteLine("\n=== REJESTR UCZNIOW ===");
                Console.WriteLine("1. Wczytaj dane z pliku");
                Console.WriteLine("2. Dodaj ucznia");
                Console.WriteLine("3. Wyswietl dane");
                Console.WriteLine("4. Wyjscie z programu");

                Console.Write("Wybierz opcje: ");
                wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        WczytajDane();
                        break;

                    case "2":
                        DodajUcznia();
                        break;

                    case "3":
                        WyswietlDane();
                        break;

                    case "4":
                        ZapiszDane();
                        Console.WriteLine("Dane zostaly zapisane.");
                        break;

                    default:
                        Console.WriteLine("Niepoprawna opcja.");
                        break;
                }

            } while (wybor != "4");
        }

        // Wczytanie danych z pliku
        static void WczytajDane()
        {
            if (!File.Exists(nazwaPliku))
            {
                Console.WriteLine("Plik nie istnieje.");
                return;
            }

            liczbaUczniow = 0;

            StreamReader reader = new StreamReader(nazwaPliku);

            string linia;

            while ((linia = reader.ReadLine()) != null)
            {
                string[] dane = linia.Split(' ');

                Uczen uczen = new Uczen();

                uczen.Imie = dane[0];
                uczen.Nazwisko = dane[1];

                uczen.Oceny = new int[3];
                uczen.Oceny[0] = Convert.ToInt32(dane[2]);
                uczen.Oceny[1] = Convert.ToInt32(dane[3]);
                uczen.Oceny[2] = Convert.ToInt32(dane[4]);

                uczniowie[liczbaUczniow] = uczen;
                liczbaUczniow++;
            }

            reader.Close();

            Console.WriteLine("Wczytano dane z pliku.");
        }

        // Dodanie nowego ucznia
        static void DodajUcznia()
        {
            if (liczbaUczniow >= 100)
            {
                Console.WriteLine("Brak miejsca w tablicy.");
                return;
            }

            Uczen uczen = new Uczen();

            Console.Write("Podaj imie: ");
            uczen.Imie = Console.ReadLine();

            Console.Write("Podaj nazwisko: ");
            uczen.Nazwisko = Console.ReadLine();

            uczen.Oceny = new int[3];

            Console.Write("Podaj ocene 1: ");
            uczen.Oceny[0] = Convert.ToInt32(Console.ReadLine());

            Console.Write("Podaj ocene 2: ");
            uczen.Oceny[1] = Convert.ToInt32(Console.ReadLine());

            Console.Write("Podaj ocene 3: ");
            uczen.Oceny[2] = Convert.ToInt32(Console.ReadLine());

            uczniowie[liczbaUczniow] = uczen;
            liczbaUczniow++;

            Console.WriteLine("Uczen zostal dodany.");
        }

        // Wyświetlenie danych i statystyk klasy
        static void WyswietlDane()
        {
            if (liczbaUczniow == 0)
            {
                Console.WriteLine("Brak uczniow.");
                return;
            }

            double sumaSrednich = 0;

            Console.WriteLine("\n=== LISTA UCZNIOW ===");

            for (int i = 0; i < liczbaUczniow; i++)
            {
                double srednia = uczniowie[i].ObliczSrednia();

                sumaSrednich += srednia;

                Console.WriteLine(
                    (i + 1) + ". " +
                    uczniowie[i].Imie + " " +
                    uczniowie[i].Nazwisko +
                    " | Oceny: " +
                    uczniowie[i].Oceny[0] + ", " +
                    uczniowie[i].Oceny[1] + ", " +
                    uczniowie[i].Oceny[2] +
                    " | Srednia: " +
                    Math.Round(srednia, 2)
                );
            }

            double sredniaKlasy = sumaSrednich / liczbaUczniow;

            Console.WriteLine("\n=== STATYSTYKI KLASY ===");
            Console.WriteLine("Liczba uczniow: " + liczbaUczniow);
            Console.WriteLine("Srednia klasy: " + Math.Round(sredniaKlasy, 2));
        }

        // Zapis danych do pliku
        static void ZapiszDane()
        {
            StreamWriter writer = new StreamWriter(nazwaPliku);

            for (int i = 0; i < liczbaUczniow; i++)
            {
                writer.WriteLine(
                    uczniowie[i].Imie + " " +
                    uczniowie[i].Nazwisko + " " +
                    uczniowie[i].Oceny[0] + " " +
                    uczniowie[i].Oceny[1] + " " +
                    uczniowie[i].Oceny[2]
                );
            }

            writer.Close();
        }
    }
}