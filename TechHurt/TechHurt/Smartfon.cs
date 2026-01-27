namespace TechHurt
{
    public class Smartfon : Produkt
    {
        public bool Ma5G { get; set; }

        public Smartfon(int id, string producent, string model, decimal cena, int ilosc, bool ma5g) 
            : base(id, producent, model, cena, ilosc)
        {
            Ma5G = ma5g;
        }
        public override string PobierzInfo()
        {
            string siec = Ma5G ? "5G" : "LTE";
            return $"[SMARTFON] {base.PobierzInfo()} | Sieć: {siec}";
        }
    }
}