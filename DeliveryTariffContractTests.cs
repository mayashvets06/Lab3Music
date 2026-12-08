using System;
using NUnit.Framework;
using Lab3Music.Tariffs;

namespace Lab3Music.Tests
{
    // Абстрактный класс с общими проверками контракта
    public abstract class DeliveryTariffContractTests
    {
        protected abstract DeliveryTariff CreateTariff();

        [TestCase(0.5)]
        [TestCase(5.0)]
        [TestCase(14.9)]
        [TestCase(40.0)]
        public void Стоимость_не_отрицательна(double weight)
        {
            var shipment = new Shipment(weight, 100, false);
            var cost = CreateTariff().Cost(shipment);
            Assert.That(cost, Is.GreaterThanOrEqualTo(0), "Стоимость должна быть >= 0");
        }

        [Test]
        public void При_увеличении_веса_стоимость_не_уменьшается()
        {
            var s1 = new Shipment(5, 100, false);
            var s2 = new Shipment(10, 100, false);
            var cost1 = CreateTariff().Cost(s1);
            var cost2 = CreateTariff().Cost(s2);
            Assert.That(cost2, Is.GreaterThanOrEqualTo(cost1));
        }

        [Test]
        public void Повторный_вызов_дает_тот_же_результат()
        {
            var s = new Shipment(5, 100, true);
            var cost1 = CreateTariff().Cost(s);
            var cost2 = CreateTariff().Cost(s);
            Assert.That(cost2, Is.EqualTo(cost1));
        }

        [Test]
        public void Вызов_с_null_отклоняется()
        {
            Assert.Throws<ArgumentNullException>(() => CreateTariff().Cost(null));
        }
    }

    // Наследники для каждой реализации
    public class StandardTariffTests : DeliveryTariffContractTests
    {
        protected override DeliveryTariff CreateTariff() => new StandardTariff();
    }

    public class ExpressTariffTests : DeliveryTariffContractTests
    {
        protected override DeliveryTariff CreateTariff() => new ExpressTariff();
    }

    public class FragileTariffTests : DeliveryTariffContractTests
    {
        protected override DeliveryTariff CreateTariff() => new FragileTariff();
    }

    // ВНИМАНИЕ: Тесты этого класса упадут, так как он нарушает контракт!
    public class BadTariffTests : DeliveryTariffContractTests
    {
        protected override DeliveryTariff CreateTariff() => new BadTariff();
    }
}
