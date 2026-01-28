using System;
using System.Collections.Generic;

abstract class Zwierze
{
    public string Nazwa { get; set; }
    public abstract void WydajDzwiek();
}

interface IKarmione
{
    void Jedz();
}

interface ITrenowane
{
    void Trenuj();
}

class Lew : Zwierze, IKarmione, ITrenowane
{
    public override void WydajDzwiek() => Console.WriteLine("Lew: Roooar!");
    public void Jedz() => Console.WriteLine("Lew je mięso.");
    public void Trenuj() => Console.WriteLine("Lew wykonuje skok przez obręcz.");
}

class Slon : Zwierze, IKarmione
{
    public override void WydajDzwiek() => Console.WriteLine("Słoń: Truuu!");
    public void Jedz() => Console.WriteLine("Słoń je trawę.");
}

class Papuga : Zwierze, IKarmione
{
    public override void WydajDzwiek() => Console.WriteLine("Papuga: Witaj!");
    public void Jedz() => Console.WriteLine("Papuga je ziarno.");
}

class Tygrys : Zwierze, IKarmione, ITrenowane
{
    public override void WydajDzwiek() => Console.WriteLine("Tygrys: Grrr!");
    public void Jedz() => Console.WriteLine("Tygrys je surową wołowinę.");
    public void Trenuj() => Console.WriteLine("Tygrys aportuje wielką piłkę.");
}

class Program
{
    static void Main()
    {
        List<Zwierze> zwierzeta = new List<Zwierze>
        {
            new Lew { Nazwa = "Simba" },
            new Slon { Nazwa = "Dumbo" },
            new Papuga { Nazwa = "Polly" },
            new Tygrys { Nazwa = "Shere Khan" }
        };

        foreach (Zwierze z in zwierzeta)
        {
            Console.WriteLine($"Zwierzę: {z.Nazwa}");
            z.WydajDzwiek();

            if (z is IKarmione karmione)
            {
                karmione.Jedz();
            }

            if (z is ITrenowane trenowane)
            {
                trenowane.Trenuj();
            }

            Console.WriteLine();
        }
    }
}