using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CarDealerApp
{
    public class Manager
    {
        private List<Car> _cars;
        private const string FileName = "cars.json";

        public Manager()
        {
            _cars = new List<Car>();
            LoadData();
        }

        public List<Car> GetAllCars()
        {
            return _cars;
        }

        public void AddCar(string brand, string model, double engineCapacity, int year, decimal price)
        {
            int newId = _cars.Count > 0 ? _cars.Max(c => c.Id) + 1 : 1;

            Car newCar = new Car
            {
                Id = newId,
                Brand = brand,
                Model = model,
                EngineCapacity = engineCapacity,
                ProductionYear = year,
                Price = price
            };

            _cars.Add(newCar);
            SaveData();
            Console.WriteLine("Pomyślnie dodano pojazd.");
        }

        public void RemoveCar(int id)
        {
            var carToRemove = _cars.FirstOrDefault(c => c.Id == id);

            if (carToRemove != null)
            {
                _cars.Remove(carToRemove);
                SaveData();
                Console.WriteLine("Pojazd został usunięty.");
            }
            else
            {
                Console.WriteLine("Nie znaleziono pojazdu o takim ID.");
            }
        }

        public void UpdateCar(int id, string newBrand, string newModel, double newEngineCapacity, int newYear, decimal newPrice)
        {
            var carToEdit = _cars.FirstOrDefault(c => c.Id == id);

            if (carToEdit != null)
            {
                carToEdit.Brand = newBrand;
                carToEdit.Model = newModel;
                carToEdit.EngineCapacity = newEngineCapacity;
                carToEdit.ProductionYear = newYear;
                carToEdit.Price = newPrice;

                SaveData();
                Console.WriteLine("Pojazd zaktualizowany.");
            }
            else
            {
                Console.WriteLine("Nie znaleziono pojazdu do edycji.");
            }
        }

        private void SaveData()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(_cars, options);
            File.WriteAllText(FileName, jsonString);
        }

        private void LoadData()
        {
            if (File.Exists(FileName))
            {
                string jsonString = File.ReadAllText(FileName);
                if (!string.IsNullOrWhiteSpace(jsonString))
                {
                    _cars = JsonSerializer.Deserialize<List<Car>>(jsonString) ?? new List<Car>();
                }
            }
        }
    }
}