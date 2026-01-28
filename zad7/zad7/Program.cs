using System;
// Poliformizm
/*
class Zwierze
{
    public virtual void DajGlos() => Console.WriteLine("Zwierzę wydaje dźwięk");
}
class Pies : Zwierze
{
    public override void DajGlos() => Console.WriteLine("Hau hau!");
}
class Kot : Zwierze
{
    public override void DajGlos() => Console.WriteLine("Miau!");
}
*/
// zadanie 7.

class Zwierze
{
    public virtual void DajGlos() => Console.WriteLine("Zwierze wydaje dzwiek");
}

class Pies : Zwierze
{
    public override void DajGlos() => Console.WriteLine("Hau hau!");
}

class Kot : Zwierze
{
    public override void DajGlos() => Console.WriteLine("Miau!");
}

class Program
{
    static void Main()
    {
        Zwierze[] zwierzeta = new Zwierze[]
        {
            new Pies(),
            new Kot(),
            new Pies()
        };

        foreach (Zwierze z in zwierzeta)
        {
            z.DajGlos();
        }
    }
}