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


//zad.5



class KontoBankowe
{
    private double saldo;

    public void Wplata(double kwota)
    {
        saldo += kwota;
    }

    public double PobierzSaldo()
    {
        return saldo;
    }

    public void Wyplata(double kwota)
    {
        if (saldo >= kwota)
        {
            saldo -= kwota;
        }
    }
}

class Program
{
    static void Main()
    {
        KontoBankowe konto = new KontoBankowe();
        konto.Wplata(500);
        konto.Wyplata(200);
        Console.WriteLine(konto.PobierzSaldo());
        
        konto.Wyplata(400);
        Console.WriteLine(konto.PobierzSaldo());
    }
}
