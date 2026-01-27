namespace TechHurt
{
    public class Ram : Produkt
    {
        public string TypDDR { get; set; } 
        public int CzestotliwoscMHz { get; set; }

        public Ram(int id, string producent, string model, decimal cena, int ilosc, string typDdr, int mhz) 
            : base(id, producent, model, cena, ilosc)
        {
            TypDDR = typDdr;
            CzestotliwoscMHz = mhz;
        }
        public override string PobierzInfo()
        {
            return $"[RAM] {base.PobierzInfo()} | Standard: {TypDDR}, Taktowanie: {CzestotliwoscMHz}MHz";
        }
    }
}