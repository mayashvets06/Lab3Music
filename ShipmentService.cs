// Dependencies.cs
namespace Lab3Music.Tariffs
{
    public interface ITimeSource { int HourOfDay(); }
    public interface IRandomSource { int Next(int max); }
    public interface IShipmentRepository { void Save(Shipment s, double price); }
}

// ShipmentService.cs
namespace Lab3Music.Tariffs
{
    public class ShipmentService
    {
        private readonly ITimeSource _time;
        private readonly IRandomSource _random;
        private readonly IShipmentRepository _repository;

        // Внедрение зависимостей через конструктор
        public ShipmentService(ITimeSource time, IRandomSource random, IShipmentRepository repository)
        {
            _time = time;
            _random = random;
            _repository = repository;
        }

        public double Register(Shipment shipment, DeliveryTariff tariff)
        {
            if (shipment == null) throw new System.ArgumentNullException(nameof(shipment));

            double price = tariff.Cost(shipment);

            // Ночная надбавка с 22:00 до 06:00
            if (_time.HourOfDay() >= 22 || _time.HourOfDay() < 6)
                price *= 1.15;

            // Лотерейная скидка (шанс 1 из 10)
            if (_random.Next(10) == 0)
                price *= 0.8;

            _repository.Save(shipment, price);
            return price;
        }
    }
}
