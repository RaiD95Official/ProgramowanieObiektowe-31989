using System;

namespace CarDealerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Manager manager = new Manager();
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("\n--- KOMIS SAMOCHODOWY ---");
                Console.WriteLine("1. Wyświetl listę samochodów");
                Console.WriteLine("2. Dodaj nowy samochód");
                Console.WriteLine("3. Usuń samochód");
                Console.WriteLine("4. Edytuj samochód");
                Console.WriteLine("5. Wyjdź");
                Console.Write("Wybierz opcję: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayCars(manager);
                        Pause();
                        break;
                    case "2":
                        AddNewCar(manager);
                        Pause();
                        break;
                    case "3":
                        DeleteCar(manager);
                        Pause();
                        break;
                    case "4":
                        EditCar(manager);
                        Pause();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Nieprawidłowa opcja.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nNaciśnij dowolny klawisz, żeby wrócić do menu...");
            Console.ReadKey();
        }

        static void DisplayCars(Manager manager)
        {
            var cars = manager.GetAllCars();
            Console.WriteLine("\n--- lista samochodów ---");
            if (cars.Count == 0)
            {
                Console.WriteLine("Brak samochodu w bazie.");
            }
            else
            {
                foreach (var car in cars)
                {
                    Console.WriteLine(car.ToString());
                }
            }
        }

        static void AddNewCar(Manager manager)
        {
            Console.WriteLine("\n--- DODAWANIE AUTA ---");
            Console.Write("Podaj markę: ");
            string brand = Console.ReadLine();
            Console.Write("Podaj model: ");
            string model = Console.ReadLine();
            
            Console.Write("Podaj pojemność silnika (np. 2,0): ");
            if (!double.TryParse(Console.ReadLine(), out double capacity)) capacity = 0;

            Console.Write("Podaj rok produkcji: ");
            if (!int.TryParse(Console.ReadLine(), out int year)) year = 0;

            Console.Write("Podaj cenę: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price)) price = 0;

            manager.AddCar(brand, model, capacity, year, price);
        }

        static void DeleteCar(Manager manager)
        {
            Console.WriteLine("\n--- USUWANIE AUTA ---");
            DisplayCars(manager);
            Console.Write("\nPodaj ID pojazdu do usunięcia: ");
            
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                manager.RemoveCar(id);
            }
            else
            {
                Console.WriteLine("Nieprawidłowy format ID.");
            }
        }

        static void EditCar(Manager manager)
        {
            Console.WriteLine("\n--- EDYTUJ AUTO ---");
            DisplayCars(manager);
            Console.Write("\nPodaj ID pojazdu do edycji: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Console.Write("Podaj nową markę: ");
                string brand = Console.ReadLine();
                Console.Write("Podaj nowy model: ");
                string model = Console.ReadLine();
                
                Console.Write("Podaj nową pojemność: ");
                if (!double.TryParse(Console.ReadLine(), out double capacity)) capacity = 0;

                Console.Write("Podaj nowy rok: ");
                if (!int.TryParse(Console.ReadLine(), out int year)) year = 0;

                Console.Write("Podaj nową cenę: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal price)) price = 0;

                manager.UpdateCar(id, brand, model, capacity, year, price);
            }
            else
            {
                Console.WriteLine("Nieprawidłowe ID.");
            }
        }
    }
}