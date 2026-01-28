using System;

interface IDrukowalne
{
    void Drukuj();
}

class Dokument : IDrukowalne
{
    public void Drukuj()
    {
        Console.WriteLine("Drukowanie dokumentu tekstowego...");
    }
}

class Zdjecie : IDrukowalne
{
    public void Drukuj()
    {
        Console.WriteLine("Renderowanie i drukowanie zdjęcia w wysokiej jakości...");
    }
}

class Program
{
    static void Main()
    {
        IDrukowalne[] elementy = 
        { 
            new Dokument(), 
            new Zdjecie() 
        };

        foreach (IDrukowalne element in elementy)
        {
            element.Drukuj();
        }
    }
}