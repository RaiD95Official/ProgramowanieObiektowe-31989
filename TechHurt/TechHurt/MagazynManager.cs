using System;
using System.Collections.Generic;
using System.IO;            
using System.Linq;
using System.Text.Json;     

namespace TechHurt
{
    public class MagazynManager
    {
        private List<Produkt> _magazyn = new List<Produkt>();
        private const string NazwaPliku = "baza_techhurt.json";

       
        public MagazynManager()
        {
            WczytajZPliku();
        }
        public void DodajProdukt(Produkt nowyProdukt)
        {
            var istniejacyProdukt = _magazyn.FirstOrDefault(p => 
                p.Producent == nowyProdukt.Producent && 
                p.Model == nowyProdukt.Model &&
                p.GetType() == nowyProdukt.GetType());

            if (istniejacyProdukt != null)
            {
                istniejacyProdukt.Ilosc += nowyProdukt.Ilosc;
                Console.WriteLine($"[INFO] Zaktualizowano ilość. Teraz masz: {istniejacyProdukt.Ilosc} szt.");
            }
            else
            {
                _magazyn.Add(nowyProdukt);
                Console.WriteLine($"[SUKCES] Dodano nowy produkt: {nowyProdukt.Model}");
            }
            
            
            ZapiszDoPliku();
        }
        public void UsunProdukt(int id)
        {
            var produktDoUsuniecia = _magazyn.FirstOrDefault(p => p.Id == id);
            if (produktDoUsuniecia != null)
            {
                _magazyn.Remove(produktDoUsuniecia);
                Console.WriteLine("[SUKCES] Produkt usunięty.");
                ZapiszDoPliku(); 
            }
            else
            {
                Console.WriteLine("[BŁĄD] Nie znaleziono produktu o takim ID.");
            }
        }
        public void WyswietlMagazyn()
        {
            Console.WriteLine("\n--- STAN MAGAZYNU ---");
            if (_magazyn.Count == 0)
            {
                Console.WriteLine("Magazyn jest pusty.");
                return;
            }

            foreach (var produkt in _magazyn)
            {
                Console.WriteLine(produkt.PobierzInfo());
            }
            Console.WriteLine("---------------------\n");
        }
        private void ZapiszDoPliku()
        {
            try
            {
                var opcje = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };
                string jsonString = JsonSerializer.Serialize(_magazyn, opcje);
                File.WriteAllText(NazwaPliku, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BŁĄD ZAPISU] {ex.Message}");
            }
        }
        private void WczytajZPliku()
        {
            if (!File.Exists(NazwaPliku)) return; 

            try
            {
                string jsonString = File.ReadAllText(NazwaPliku);
                
               
                var opcje = new JsonSerializerOptions { IncludeFields = true };
                _magazyn = JsonSerializer.Deserialize<List<Produkt>>(jsonString, opcje) ?? new List<Produkt>();
            }
            catch (Exception)
            {
                Console.WriteLine("[INFO] Nie udało się wczytać poprzednich danych lub plik jest uszkodzony.");
                _magazyn = new List<Produkt>();
            }
        }
    }
}