using System;
using System.Collections.Generic;

abstract class Pojazd
{
    public string Marka { get; set; }

    public abstract void UruchomSilnik();

    public void Info()
    {
        Console.WriteLine($"Pojazd marki {Marka}");
    }
}

class Samochod : Pojazd
{
    public override void UruchomSilnik()
    {
        Console.WriteLine("Silnik samochodu został uruchomiony");
    }
}

class Motocykl : Pojazd
{
    public override void UruchomSilnik()
    {
        Console.WriteLine("Motocykl odpala z głośnym dźwiękiem");
    }
}

class Ciezarowka : Pojazd
{
    public override void UruchomSilnik()
    {
        Console.WriteLine("Silnik ciężarówki huczy basem i dymi z rury");
    }
}

class Program
{
    static void Main()
    {
        List<Pojazd> listaPojazdow = new List<Pojazd>
        {
            new Samochod { Marka = "Toyota" },
            new Motocykl { Marka = "Yamaha" },
            new Ciezarowka { Marka = "Volvo" }
        };

        foreach (Pojazd p in listaPojazdow)
        {
            p.Info();
            p.UruchomSilnik();
            Console.WriteLine();
        }
    }
}