

using System;


class Program
{
    static void Main(string[] args)
    {
        // Zadanie 1
        Console.WriteLine("Zadanie 1");
        string haslo = ""; 

        while (haslo != "admin123")
        {
            Console.Write("Podaj hasło: ");
            haslo = Console.ReadLine();
        }
        Console.WriteLine("Zalogowano pomyślnie!\n");


        // Zadanie 2 Poproś użytkownika o podanie liczby większej od zera, jeśli poda liczbę ujemną lub 0 - zapytaj ponownie
        Console.WriteLine("Zadanie 2");
        int liczba;

        do
        {
            Console.Write("Podaj liczbę większą od zera: ");
            string input = Console.ReadLine();
            
            if (!int.TryParse(input, out liczba))
            {
                liczba = -1; 
            }

        } while (liczba <= 0);

        Console.WriteLine($"Brawo! Podałeś poprawną liczbę: {liczba}\n");


        // Zadanie 3 Utwórz tablicę z 5 nazwami miast i wypisz każde miasto w osobnej linii
        Console.WriteLine("Zadanie 3");
        string[] miasta = { "Warszawa", "Kraków", "Gdańsk", "Wrocław", "Poznań" };

        foreach (string miasto in miasta)
        {
            Console.WriteLine(miasto);
        }

        Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
        Console.ReadKey();
    }
}