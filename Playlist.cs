using System;
using System.Collections.Generic;
using System.Linq;
using Lab3Music.Models;

namespace Lab3Music.Services
{
    public class Playlist
    {
        private readonly List<MediaItem> _items = new List<MediaItem>();
        private MediaItem _currentItem;

        public string Name { get; }
        public ISelectionRule SelectionRule { get; set; }

        public Playlist(string name, ISelectionRule rule)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Имя плейлиста пустое.");
            Name = name;
            SelectionRule = rule;
        }

        public void Add(MediaItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (_items.Any(x => x.Number == item.Number)) throw new InvalidOperationException("Элемент с таким номером уже есть.");
            _items.Add(item);
        }

        public bool Remove(int number)
        {
            var item = _items.FirstOrDefault(x => x.Number == number);
            if (item != null) { _items.Remove(item); return true; }
            return false;
        }

        // Найти по номеру
        public MediaItem FindByNumber(int number)
        {
            return _items.FirstOrDefault(x => x.Number == number);
        }

        // Выбрать следующий
        public MediaItem Next()
        {
            _currentItem = SelectionRule.SelectNext(_items, _currentItem);
            return _currentItem;
        }

        // Проиграть текущий
        public void PlayCurrent(int times = 1)
        {
            if (_currentItem == null) throw new InvalidOperationException("Сначала выберите элемент.");
            _currentItem.Play(times);
        }

        // Суммарная длительность
        public int TotalDurationSeconds()
        {
            int sum = 0;
            // МУТАЦИЯ 4: Пропустить первый трек 
            // bool isFirst = true;
            foreach (var item in _items)
            {
                // if (isFirst) { isFirst = false; continue; }
                if (item is Track track) sum += track.Duration.TotalSeconds;
            }
            return sum;
        }

        // Самый популярный
        public MediaItem MostPlayed()
        {
            if (_items.Count == 0) return null;

            // МУТАЦИЯ 5: Вернуть первый по списку вместо самого популярного
            MediaItem best = _items[0];
            foreach (var item in _items)
            {
                if (item.PlayCount > best.PlayCount) best = item;
            }
            return best;

            //return _items[0];
        }

        // Сортировка по прослушиваниям
        public List<MediaItem> SortedByPlayCountDesc()
        {
            return _items.OrderByDescending(x => x.PlayCount).ToList();
        }

        public void PrintAll()
        {
            Console.WriteLine($"\n=== Плейлист: {Name} ===");
            if (_items.Count == 0) Console.WriteLine("(пусто)");
            foreach (var item in _items) Console.WriteLine(item.ToString());
        }
    }
}
