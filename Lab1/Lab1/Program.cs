//zad. 1 Pętla while
/* int count = 0;
while (count < 5)
{
    Console.WriteLine($"Interacja numer {count}");
    count++;
} */

// zad. 2 Pętla do...while
/* string password;
do
{
    Console.Write("Podaj hasło: ");
    password = Console.ReadLine();
} while (password != "admin123");
Console.WriteLine("Zalogowano pomyślnie"); */

// zad.3 pętla foreach
/* string[] fruits = { "jabłko", "banan", "gruszka" };
foreach (string fruit in fruits)
{
    Console.WriteLine($"Owoc: {fruit}");
} */

// zadanie 3: Utwórz tablicę z nazwami miast

/* string[] miasta = { "Poznań", "Warszawa", "Gdańsk", "Toruń", "Gniezno" };
foreach (string miasto in miasta)
{
        Console.WriteLine($"Miasto: {miasto}");
} */


//Sklep
const int requiredAge = 18;
const string accessDeniedMessage = "Musisz mieć 18 lat";
const string accessAllowedMessage = "Witamy w sklepie";

int age = 19;
Console.WriteLine("Podaj swój wiek");
if (age >= requiredAge)
{
    Console.WriteLine(accessAllowedMessage);
}
else
{
    Console.WriteLine(accessDeniedMessage);
}

    




