using System;

namespace TechHurt
{
    class Program
    {
        static MagazynManager manager = new MagazynManager();

        static void Main(string[] args)
        {
            bool dziala = true;

            while (dziala)
            {
                Console.Clear(); 
                Console.WriteLine("========================================");
                Console.WriteLine("    SYSTEM TECH-HURT - MENU GŁÓWNE");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Wyświetl stan magazynu");
                Console.WriteLine("2. Dodaj nowy produkt / Dostawa");
                Console.WriteLine("3. Usuń produkt");
                Console.WriteLine("4. Wyjdź");
                Console.WriteLine("========================================");
                Console.Write("Wybierz opcję: ");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        manager.WyswietlMagazyn();
                        WcisnijEnter();
                        break;
                    case "2":
                        MenuDodawania();
                        break;
                    case "3":
                        MenuUsuwania();
                        break;
                    case "4":
                        dziala = false;
                        Console.WriteLine("Zamykanie programu...");
                        break;
                    default:
                        Console.WriteLine("Nieznana opcja!");
                        WcisnijEnter();
                        break;
                }
            }
        }
        static void MenuDodawania()
        {
            Console.Clear();
            Console.WriteLine("--- DODAWANIE PRODUKTU ---");
            Console.WriteLine("Wybierz typ sprzętu:");
            Console.WriteLine("1. Procesor");
            Console.WriteLine("2. Karta Graficzna");
            Console.WriteLine("3. Dysk");
            Console.WriteLine("4. Peryferia (Mysz, Klawiatura, Monitor itp.)");
            Console.WriteLine("0. Wróć do menu głównego");

            string typ = Console.ReadLine();
            if (typ == "0") return; 

            try
            {
                Console.Write("Podaj Producenta: ");
                string producent = Console.ReadLine();

                Console.Write("Podaj Model: ");
                string model = Console.ReadLine();

                Console.Write("Podaj Cenę (PLN): ");
                decimal cena = decimal.Parse(Console.ReadLine());

                Console.Write("Podaj Ilość: ");
                int ilosc = int.Parse(Console.ReadLine());
                
                int id = new Random().Next(1000, 9999);
                
                if (typ == "1") 
                {
                    Console.Write("Liczba rdzeni: ");
                    int rdzenie = int.Parse(Console.ReadLine());
                    Console.Write("Taktowanie (np. 3,5): ");
                    double zegar = double.Parse(Console.ReadLine());

                    manager.DodajProdukt(new Procesor(id, producent, model, cena, ilosc, rdzenie, zegar));
                }
                else if (typ == "2") 
                {
                    Console.Write("VRAM (GB): ");
                    int vram = int.Parse(Console.ReadLine());

                    manager.DodajProdukt(new KartaGraficzna(id, producent, model, cena, ilosc, vram));
                }
                else if (typ == "3") 
                {
                    Console.Write("Typ (SSD/HDD/M.2): ");
                    string rodzajDysku = Console.ReadLine();
                    Console.Write("Pojemność (GB): ");
                    int poj = int.Parse(Console.ReadLine());

                    manager.DodajProdukt(new Dysk(id, producent, model, cena, ilosc, rodzajDysku, poj));
                }
                else if (typ == "4") 
                {
                    Console.Write("Rodzaj (np. Mysz, Monitor): ");
                    string rodzaj = Console.ReadLine();

                    manager.DodajProdukt(new Peryferia(id, producent, model, cena, ilosc, rodzaj));
                }
                else
                {
                    Console.WriteLine("Niepoprawny wybór typu.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("BŁĄD: Wprowadzono błędne dane liczbowe!");
            }
            
            WcisnijEnter();
        }
        static void MenuUsuwania()
        {
            Console.Write("Podaj ID produktu do usunięcia: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                manager.UsunProdukt(id);
            }
            else
            {
                Console.WriteLine("Błędne ID.");
            }
            WcisnijEnter();
        }
        static void WcisnijEnter()
        {
            Console.WriteLine("\nWciśnij ENTER, aby kontynuować...");
            Console.ReadLine();
        }
    }
}