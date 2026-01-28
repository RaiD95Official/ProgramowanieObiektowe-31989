using System;

// Klasa i obiekt
// Ćwiczenie

class Samochod
{
    public string Marka;
    public int RokProdukcji;
    public void Jedz()
    {
        Console.WriteLine($"{Marka} jedzie!");
    }
}


// zadanie
class Osoba
{
    public string Imie;
    public int Wiek;

    public void PrzedstawSie()
    {
        Console.WriteLine($"Cześć, mam na imię {Imie} i mam {Wiek} lat.");
    }
}

class Program
{
    static void Main()
    {
        Osoba osoba1 = new Osoba();
        osoba1.Imie = "Anna";
        osoba1.Wiek = 25;
        osoba1.PrzedstawSie();

        Osoba osoba2 = new Osoba();
        osoba2.Imie = "Marek";
        osoba2.Wiek = 30;
        osoba2.PrzedstawSie();
        
        Osoba osoba3 = new Osoba();
        osoba3.Imie = "Kamil";
        osoba3.Wiek = 19;
        osoba3.PrzedstawSie();
    }
}