using NUnit.Framework;
using NSubstitute;
using Lab3Music.Tariffs;

namespace Lab3Music.Tests
{
    [TestFixture]
    public class ShipmentServiceNSubstituteTests
    {
        [Test]
        public void Тест_ночной_надбавки_через_NSubstitute()
        {
            var time = Substitute.For<ITimeSource>();
            var random = Substitute.For<IRandomSource>();
            var repo = Substitute.For<IShipmentRepository>();

            time.HourOfDay().Returns(23); // Настраиваем ночь
            random.Next(10).Returns(5);   // Скидки нет

            var service = new ShipmentService(time, random, repo);
            var result = service.Register(new Shipment(10, 100, false), new StandardTariff());

            Assert.That(result, Is.EqualTo(1150)); // 1000 * 1.15
        }

        [Test]
        public void Проверка_взаимодействия_метод_Save_вызван_один_раз()
        {
            var time = Substitute.For<ITimeSource>();
            var random = Substitute.For<IRandomSource>();
            var repo = Substitute.For<IShipmentRepository>();

            time.HourOfDay().Returns(12);
            random.Next(10).Returns(5);

            var service = new ShipmentService(time, random, repo);
            var shipment = new Shipment(10, 100, false);

            service.Register(shipment, new StandardTariff());

            // Метод Save вызван ровно 1 раз с нужными аргументами
            repo.Received(1).Save(shipment, 1000);
        }
    }
}
