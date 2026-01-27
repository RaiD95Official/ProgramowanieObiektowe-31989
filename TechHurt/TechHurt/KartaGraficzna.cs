namespace TechHurt
{
    public class KartaGraficzna : Produkt
    {
        public int Vram { get; set; }

        public KartaGraficzna(int id, string producent, string model, decimal cena, int ilosc, int vram) 
            : base(id, producent, model, cena, ilosc)
        {
            Vram = vram;
        }

        public override string PobierzInfo()
        {
            return $"[GPU] {base.PobierzInfo()} | VRAM: {Vram}GB";
        }
    }
}