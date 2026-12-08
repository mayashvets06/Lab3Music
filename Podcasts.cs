using System;

namespace Lab3Music.Models
{
    public class Podcast : MediaItem
    {
        public int EpisodesCount { get; }
        public Podcast(int number, string title, int episodes) : base(number, title)
        {
            if (episodes <= 0) throw new ArgumentException("Эпизодов должно быть > 0.");
            EpisodesCount = episodes;
        }
        public override string GetDetails() => $"Подкаст, эпизодов: {EpisodesCount}";
    }

    public class Audiobook : MediaItem
    {
        public int BookmarkPosition { get; private set; }
        public Audiobook(int number, string title) : base(number, title) { BookmarkPosition = 0; }
        public void SetBookmark(int pos)
        {
            if (pos < 0) throw new ArgumentException("Закладка не может быть отрицательной.");
            BookmarkPosition = pos;
        }
        public override string GetDetails() => $"Аудиокнига, закладка на {BookmarkPosition} сек.";
    }

    public class RadioStream : MediaItem
    {
        public string Url { get; }
        public RadioStream(int number, string title, string url) : base(number, title)
        {
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("URL не может быть пустым.");
            Url = url.Trim();
        }
        public override string GetDetails() => $"Радиопоток, ссылка: {Url}";
    }
}
