using System;

// Dziedziczenie
/*
class Zwierze
{
    public void Jedz() => Console.WriteLine("Zwierzę je");
}
class Pies : Zwierze
{
    public void Szczekaj() => Console.WriteLine("Hau hau!");
} 
*/
// zadanie 6.



class Zwierze
{
    public void Jedz() => Console.WriteLine("Zwierze je");
}

class Pies : Zwierze
{
    public void Szczekaj() => Console.WriteLine("Hau hau!");
}

class Kot : Zwierze
{
    public void Miaucz() => Console.WriteLine("Miau!");
}

class Program
{
    static void Main()
    {
        Pies pies = new Pies();
        pies.Jedz();
        pies.Szczekaj();

        Kot kot = new Kot();
        kot.Jedz();
        kot.Miaucz();
    }
}