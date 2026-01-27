namespace TechHurt
{
    public class Procesor : Produkt
    {
        
        public int Rdzenie { get; set; }
        public double Taktowanie { get; set; } 

        
        public Procesor(int id, string producent, string model, decimal cena, int ilosc, int rdzenie, double taktowanie) 
            : base(id, producent, model, cena, ilosc)
        {
            Rdzenie = rdzenie;
            Taktowanie = taktowanie;
        }
        public override string PobierzInfo()
        {
            return $"[CPU] {base.PobierzInfo()} | Rdzenie: {Rdzenie}, Zegar: {Taktowanie}GHz";
        }
    }
}