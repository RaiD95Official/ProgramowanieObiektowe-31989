namespace TechHurt
{
    public class PlytaGlowna : Produkt
    {
        public string Socket { get; set; } 
        public string Chipset { get; set; } 

        public PlytaGlowna(int id, string producent, string model, decimal cena, int ilosc, string socket, string chipset) 
            : base(id, producent, model, cena, ilosc)
        {
            Socket = socket;
            Chipset = chipset;
        }
        public override string PobierzInfo()
        {
            return $"[MOBO] {base.PobierzInfo()} | Socket: {Socket}, Chipset: {Chipset}";
        }
    }
}