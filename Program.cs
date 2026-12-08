using System;
using Lab3Music.Models;
using Lab3Music.Services;

namespace Lab3Music
{
    internal static class Program
    {
        private static Playlist _playlist = new Playlist("Мой Микс", new SequentialRule());
        private static int _nextNumber = 1;

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Демо-данные
            _playlist.Add(new Track(_nextNumber++, "Bohemian Rhapsody", "Queen", 355));
            _playlist.Add(new Podcast(_nextNumber++, "Разбор полетов", 12));

            while (true)
            {
                PrintMenu();
                string choice = (Console.ReadLine() ?? "").Trim();

                try
                {
                    switch (choice)
                    {
                        case "1": AddTrack(); break;
                        case "2": AddPodcast(); break;
                        case "3": ShowAll(); break;
                        case "4": PlayNext(); break;
                        case "5": ShowTotalDuration(); break;
                        case "6": ShowMostPlayed(); break;
                        case "7": RemoveByNumber(); break;
                        case "0": return;
                        default: Console.WriteLine("Неизвестная команда."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }

                Console.WriteLine("\nНажми Enter, чтобы продолжить...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("===== ПЛЕЙЛИСТ =====");
            Console.WriteLine("1 — добавить трек");
            Console.WriteLine("2 — добавить подкаст");
            Console.WriteLine("3 — показать всё");
            Console.WriteLine("4 — проиграть следующий элемент");
            Console.WriteLine("5 — суммарная длительность (только треки)");
            Console.WriteLine("6 — самый популярный");
            Console.WriteLine("7 — удалить по номеру");
            Console.WriteLine("0 — выход");
            Console.Write("Твой выбор: ");
        }

        private static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            if (!int.TryParse((Console.ReadLine() ?? "").Trim(), out int value))
                throw new ArgumentException("Нужно целое число.");
            return value;
        }

        private static string ReadString(string prompt)
        {
            Console.Write(prompt);
            return (Console.ReadLine() ?? "").Trim();
        }

        private static void AddTrack()
        {
            string title = ReadString("Название: ");
            string artist = ReadString("Исполнитель: ");
            int duration = ReadInt("Длительность (сек): ");
            var track = new Track(_nextNumber++, title, artist, duration);
            _playlist.Add(track);
            Console.WriteLine("Трек добавлен.");
        }

        private static void AddPodcast()
        {
            string title = ReadString("Название: ");
            int episodes = ReadInt("Эпизодов: ");
            _playlist.Add(new Podcast(_nextNumber++, title, episodes));
            Console.WriteLine("Подкаст добавлен.");
        }

        private static void ShowAll() => _playlist.PrintAll();

        private static void PlayNext()
        {
            var next = _playlist.Next();
            if (next == null) { Console.WriteLine("Плейлист пуст."); return; }
            int times = ReadInt("Сколько раз прослушать?: ");
            _playlist.PlayCurrent(times);
            Console.WriteLine("Проиграно: " + next);
        }

        private static void ShowTotalDuration()
        {
            Console.WriteLine("Суммарная длительность треков: " + _playlist.TotalDurationSeconds() + " сек.");
        }

        private static void ShowMostPlayed()
        {
            var best = _playlist.MostPlayed();
            Console.WriteLine(best == null ? "Пусто." : "Самый популярный: " + best);
        }

        private static void RemoveByNumber()
        {
            int number = ReadInt("Номер для удаления: ");
            Console.WriteLine(_playlist.Remove(number) ? "Удалено." : "Не найдено.");
        }
    }
}
