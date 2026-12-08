using System;
using NUnit.Framework;
using Lab3Music.Models;

namespace Lab3Music.Tests
{
    [TestFixture]
    public class TrackTests
    {
        // Правило 1: длительность от 1 до 3600
        [TestCase(1)]
        [TestCase(3600)]
        public void Допустимая_длительность(int duration)
        {
            var t = new Track(1, "Title", "Artist", duration);
            Assert.That(t.Duration.TotalSeconds, Is.EqualTo(duration));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(3601)]
        public void Недопустимая_длительность_отклоняется(int duration)
        {
            Assert.Throws<ArgumentException>(() => new Track(1, "Title", "Artist", duration));
        }

        // Правило 2: название непустое
        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        public void Пустое_название_отклоняется(string title)
        {
            Assert.Throws<ArgumentException>(() => new Track(1, title, "Artist", 100));
        }

        // Правило 3: счётчик прослушиваний только растёт
        [Test]
        public void Play_увеличивает_счётчик()
        {
            var t = new Track(1, "Title", "Artist", 100);
            t.Play(5);
            Assert.That(t.PlayCount, Is.EqualTo(5));
        }

        [TestCase(0)]
        [TestCase(-2)]
        public void Уменьшение_или_ноль_прослушиваний_отклоняется(int times)
        {
            var t = new Track(1, "Title", "Artist", 100);
            Assert.Throws<ArgumentException>(() => t.Play(times));
            Assert.That(t.PlayCount, Is.EqualTo(0)); // Состояние не изменилось
        }

        // Правило 4: защита массива жанров
        [Test]
        public void GetGenres_возвращает_копию()
        {
            var t = new Track(1, "Title", "Artist", 100);
            t.AddGenre(new Genre("Rock"));

            var copy = t.GetGenres();
            copy[0] = new Genre("HACKED"); // Пытаемся испортить копию

            var real = t.GetGenres();
            Assert.That(real[0].Name, Is.EqualTo("Rock")); // Оригинал не изменился
        }
    }
}
