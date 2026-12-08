using System;
using System.Collections.Generic;
using NUnit.Framework;
using Lab3Music.Tariffs;

namespace Lab3Music.Tests
{
    // Ручные дублёры (Заглушки)
    public class StubTimeSource : ITimeSource
    {
        public int CurrentHour { get; set; }
        public int HourOfDay() => CurrentHour;
    }

    public class StubRandomSource : IRandomSource
    {
        public int ValueToReturn { get; set; }
        public int Next(int max) => ValueToReturn;
    }

    // Фейк (хранилище в памяти)
    public class InMemoryRepository : IShipmentRepository
    {
        public List<double> SavedPrices { get; } = new List<double>();
        public void Save(Shipment s, double price) => SavedPrices.Add(price);
    }

    [TestFixture]
    public class ShipmentServiceTests
    {
        [TestCase(23, 1.15)] // Ночь, коэффициент 1.15
        [TestCase(12, 1.0)]  // День, коэффициент 1.0
        public void Тест_ночной_надбавки(int hour, double expectedMultiplier)
        {
            var time = new StubTimeSource { CurrentHour = hour };
            var random = new StubRandomSource { ValueToReturn = 5 }; // Скидки нет (5 != 0)
            var repo = new InMemoryRepository();
            var service = new ShipmentService(time, random, repo);
            var shipment = new Shipment(10, 100, false);
            var tariff = new StandardTariff(); // 500 + 10*50 = 1000

            double result = service.Register(shipment, tariff);

            Assert.That(result, Is.EqualTo(1000 * expectedMultiplier));
        }

        [TestCase(0, 0.8)] // Выпал 0, скидка 20% (коэффициент 0.8)
        [TestCase(1, 1.0)] // Выпал 1, скидки нет
        public void Тест_лотерейной_скидки(int randomValue, double expectedMultiplier)
        {
            var time = new StubTimeSource { CurrentHour = 12 }; // День, надбавки нет
            var random = new StubRandomSource { ValueToReturn = randomValue };
            var repo = new InMemoryRepository();
            var service = new ShipmentService(time, random, repo);
            var shipment = new Shipment(10, 100, false);
            var tariff = new StandardTariff();

            double result = service.Register(shipment, tariff);

            Assert.That(result, Is.EqualTo(1000 * expectedMultiplier));
        }

        [Test]
        public void Тест_сохранения_в_хранилище()
        {
            var time = new StubTimeSource { CurrentHour = 12 };
            var random = new StubRandomSource { ValueToReturn = 1 };
            var repo = new InMemoryRepository();
            var service = new ShipmentService(time, random, repo);
            var shipment = new Shipment(10, 100, false);

            service.Register(shipment, new StandardTariff());

            Assert.That(repo.SavedPrices.Count, Is.EqualTo(1));
            Assert.That(repo.SavedPrices[0], Is.EqualTo(1000));
        }
    }
}
