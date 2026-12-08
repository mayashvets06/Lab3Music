using System;

namespace Lab3Music.Tariffs
{
    public class StandardTariff : DeliveryTariff
    {
        public double Cost(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            return 500 + shipment.Weight * 50;
        }
    }

    public class ExpressTariff : DeliveryTariff
    {
        public double Cost(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            return 1000 + shipment.Weight * 100 + shipment.Distance * 5;
        }
    }

    public class FragileTariff : DeliveryTariff
    {
        public double Cost(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            double baseCost = 700 + shipment.Weight * 60;
            return shipment.IsFragile ? baseCost * 1.5 : baseCost;
        }
    }

    // НАРУШИТЕЛЬ КОНТРАКТА: отрицательная стоимость при весе больше 10.
    public class BadTariff : DeliveryTariff
    {
        public double Cost(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            if (shipment.Weight > 10) return -100; // Нарушение 1-го правила!
            return 500 + shipment.Weight * 50;
        }
    }
}
