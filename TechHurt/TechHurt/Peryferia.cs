namespace TechHurt
{
    public class Peryferia : Produkt
    {
        public string Rodzaj { get; set; } 

        public Peryferia(int id, string producent, string model, decimal cena, int ilosc, string rodzaj) 
            : base(id, producent, model, cena, ilosc)
        {
            Rodzaj = rodzaj;
        }
        public override string PobierzInfo()
        {
            
            return $"[{Rodzaj.ToUpper()}] {base.PobierzInfo()}";
        }
    }
}