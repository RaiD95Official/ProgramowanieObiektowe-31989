using System;
using System.Text.Json.Serialization;
namespace TechHurt
{
    [JsonDerivedType(typeof(Procesor), typeDiscriminator: "Procesor")]
    [JsonDerivedType(typeof(KartaGraficzna), typeDiscriminator: "KartaGraficzna")]
    [JsonDerivedType(typeof(Dysk), typeDiscriminator: "Dysk")]
    [JsonDerivedType(typeof(Ram), typeDiscriminator: "Ram")]
    [JsonDerivedType(typeof(PlytaGlowna), typeDiscriminator: "PlytaGlowna")]
    [JsonDerivedType(typeof(Smartfon), typeDiscriminator: "Smartfon")]
    [JsonDerivedType(typeof(Peryferia), typeDiscriminator: "Peryferia")]   
    public abstract class Produkt
    {
        public int Id { get; set; }
        
       
        public string Producent { get; set; } 
        public string Model { get; set; }     
        public int Ilosc { get; set; }
        
        private decimal _cena;
        public decimal Cena
        {
            get { return _cena; }
            set
            {
                if (value < 0)
                {
                    
                    _cena = 0; 
                }
                else
                {
                    _cena = value;
                }
            }
        }
        public Produkt(int id, string producent, string model, decimal cena, int ilosc)
        {
            Id = id;
            Producent = producent;
            Model = model;
            Cena = cena;
            Ilosc = ilosc;
        }
        public virtual string PobierzInfo()
        {
            return $"[ID: {Id}] {Producent} {Model} | Cena: {Cena} PLN | Stan: {Ilosc} szt.";
        }
    }
}