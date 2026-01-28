using System;

// Mini projekt
/*
class Pojazd
{
    public virtual void Start() => Console.WriteLine("Pojazd uruchomiony");
}

class Samochód : Pojazd
{
    public void Jedz() => Console.WriteLine("Samochód jedzie");
}

class ElektrycznySamochód : Samochód
{
    public void Laduj() => Console.WriteLine ("Ładowanie baterii...");
} 
*/

// Zadanie 8.



class Pojazd
{
    public virtual void Start() => Console.WriteLine("Pojazd uruchomiony");
}

class Samochod : Pojazd
{
    public void Jedz() => Console.WriteLine("Samochód jedzie");
}

class ElektrycznySamochod : Samochod
{
    public void Laduj() => Console.WriteLine("Ładowanie baterii...");
}

class Program
{
    static void Main()
    {
        ElektrycznySamochod mojElektryk = new ElektrycznySamochod();
        mojElektryk.Start();
        mojElektryk.Jedz();
        mojElektryk.Laduj();
    }
}