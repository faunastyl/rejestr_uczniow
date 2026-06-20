Zadanie: Rejestr uczniów (C# – aplikacja konsolowa) 

Opis 

Napisz aplikację konsolową w języku C#, która zarządza listą uczniów. Dane są przechowywane w tablicy obiektów klasy Uczen, a przy wyjściu zapisywane do pliku tekstowego. 

Definicja klasy Uczen 

class Uczen 
{ 
    public string Imie; 
    public string Nazwisko; 
    public int[] Oceny; 
 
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

Menu programu 

1. Wczytaj dane z pliku 
2. Dodaj ucznia 
3. Wyświetl dane 
4. Wyjście z programu 

Funkcjonalności 

1. Wczytaj dane z pliku (dane.txt, format: Imię Nazwisko ocena1 ocena2 ocena3) 
2. Dodaj ucznia (imię, nazwisko, 3 oceny) 
3. Wyświetl dane wraz ze średnią oraz statystykami klasy 
4. Przy wyjściu zapisz dane do pliku 

Wymagania techniczne 

- Tablica: Uczen[] uczniowie = new Uczen[100] 
- Zmienna licznikowa 
- Pętle, instrukcje warunkowe 
- Operacje na plikach (StreamReader, StreamWriter) 

Dodatkowe (opcjonalne) 

- Walidacja ocen 
- Sortowanie uczniów 
- Dynamiczna liczba ocen 
- Użycie List<Uczen> 