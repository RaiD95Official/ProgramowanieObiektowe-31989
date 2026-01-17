namespace CarDealerApp
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double EngineCapacity { get; set; }
        public int ProductionYear { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | {Brand} {Model} ({EngineCapacity} L) | Rok: {ProductionYear} | Cena: {Price} PLN";
        }
    }
}