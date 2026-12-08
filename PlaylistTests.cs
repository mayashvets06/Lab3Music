using System;
using NUnit.Framework;
using Lab3Music.Models;
using Lab3Music.Services;

namespace Lab3Music.Tests
{
    [TestFixture]
    public class PlaylistTests
    {
        [Test]
        public void Суммарная_длительность_суммирует_только_треки()
        {
            var p = new Playlist("Test", new SequentialRule());
            p.Add(new Track(1, "A", "B", 100));
            p.Add(new Track(2, "C", "D", 200));
            p.Add(new Podcast(3, "Podcast", 10)); // Подкаст не имеет Duration, он не должен попасть в сумму

            Assert.That(p.TotalDurationSeconds(), Is.EqualTo(300));
        }

        [Test]
        public void Поиск_самого_популярного()
        {
            var p = new Playlist("Test", new SequentialRule());
            var t1 = new Track(1, "A", "B", 100);
            var t2 = new Track(2, "C", "D", 100);

            t2.Play(10); // Делаем второй трек популярнее

            p.Add(t1);
            p.Add(t2);

            Assert.That(p.MostPlayed(), Is.EqualTo(t2));
        }

        [Test]
        public void Добавление_дубликата_номера_вызывает_ошибку()
        {
            var p = new Playlist("Test", new SequentialRule());
            p.Add(new Track(1, "A", "B", 100));

            // Пытаемся добавить элемент с таким же номером (1)
            Assert.Throws<InvalidOperationException>(() =>
                p.Add(new Track(1, "C", "D", 100)));
        }
    }
}
