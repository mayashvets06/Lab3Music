namespace Lab3Music.Tariffs
{
    public class Shipment
    {
        public double Weight { get; }
        public double Distance { get; }
        public bool IsFragile { get; }

        public Shipment(double weight, double distance, bool isFragile)
        {
            Weight = weight;
            Distance = distance;
            IsFragile = isFragile;
        }
    }
}
