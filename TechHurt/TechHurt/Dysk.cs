namespace TechHurt
{
    public class Dysk : Produkt
    {
        public string Typ { get; set; }
        public int PojemnoscGB { get; set; }

        public Dysk(int id, string producent, string model, decimal cena, int ilosc, string typ, int pojemnosc) 
            : base(id, producent, model, cena, ilosc)
        {
            Typ = typ;
            PojemnoscGB = pojemnosc;
        }
        public override string PobierzInfo()
        {
            return $"[DYSK] {base.PobierzInfo()} | Typ: {Typ}, Pojemność: {PojemnoscGB}GB";
        }
    }
}