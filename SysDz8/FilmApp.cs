using System;
using System.Collections.Generic;
using System.Linq;

namespace SysDz8
{
    class FilmApp
    {
        public static void Run()
        {
            List<Film> films = new List<Film>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Додати фільм");
                Console.WriteLine("2. Повна інфа");
                Console.WriteLine("3. Коротка інфа");
                Console.WriteLine("4. Хто де грав");
                Console.WriteLine("5. Назад");
                Console.Write("-> ");
                string cmd = Console.ReadLine();

                if (cmd == "1") AddFilm(films);
                else if (cmd == "2") FullInfo(films);
                else if (cmd == "3") ShortInfo(films);
                else if (cmd == "4") ByActor(films);
                else if (cmd == "5") break;
            }
        }

        static void AddFilm(List<Film> films)
        {
            Console.Clear();
            Console.Write("Назва: ");
            string title = Console.ReadLine();
            Console.Write("Жанр: ");
            string genre = Console.ReadLine();
            Console.Write("Режисер: ");
            string dir = Console.ReadLine();
            Console.Write("Рік: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Хвилин: ");
            int dur = int.Parse(Console.ReadLine());
            Console.Write("Студія: ");
            string studio = Console.ReadLine();

            List<Actor> actors = new List<Actor>();
            Console.WriteLine("Актори (Enter - стоп):");
            while (true)
            {
                Console.Write("Ім'я: ");
                string name = Console.ReadLine();
                if (string.IsNullOrEmpty(name)) break;
                Console.Write("Роль: ");
                string role = Console.ReadLine();
                actors.Add(new Actor { Name = name, Role = role });
            }

            films.Add(new Film { Title = title, Genre = genre, Director = dir, Year = year, Duration = dur, Studio = studio, Actors = actors });
            Console.WriteLine("Додано");
            Console.ReadKey();
        }

        static void FullInfo(List<Film> films)
        {
            Console.Write("Назва: ");
            string title = Console.ReadLine();
            var f = films.FirstOrDefault(x => x.Title.ToLower() == title.ToLower());
            if (f == null)
            {
                Console.WriteLine("Нема");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine($"Назва: {f.Title}");
            Console.WriteLine($"Жанр: {f.Genre}");
            Console.WriteLine($"Режисер: {f.Director}");
            Console.WriteLine($"Рік: {f.Year}");
            Console.WriteLine($"Тривалість: {f.Duration} хв");
            Console.WriteLine($"Студія: {f.Studio}");
            Console.WriteLine("Актори:");
            foreach (var a in f.Actors)
                Console.WriteLine($"  {a.Name} - {a.Role}");
            Console.ReadKey();
        }

        static void ShortInfo(List<Film> films)
        {
            Console.Write("Назва: ");
            string title = Console.ReadLine();
            var f = films.FirstOrDefault(x => x.Title.ToLower() == title.ToLower());
            if (f == null)
            {
                Console.WriteLine("Не існує");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine($"{f.Title} ({f.Year}) - {f.Genre}");
            Console.ReadKey();
        }

        static void ByActor(List<Film> films)
        {
            Console.Write("Ім'я актора: ");
            string name = Console.ReadLine();
            Console.Clear();
            Console.WriteLine($"Фільми з {name}:");
            bool found = false;
            foreach (var f in films)
            {
                foreach (var a in f.Actors)
                {
                    if (a.Name.ToLower() == name.ToLower())
                    {
                        Console.WriteLine($"{f.Title} ({f.Year}) - роль: {a.Role}");
                        found = true;
                    }
                }
            }
            if (!found) Console.WriteLine("Нічого не знайдено");
            Console.ReadKey();
        }
    }

    class Film
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Director { get; set; }
        public int Year { get; set; }
        public int Duration { get; set; }
        public string Studio { get; set; }
        public List<Actor> Actors { get; set; } = new List<Actor>();
    }

    class Actor
    {
        public string Name { get; set; }
        public string Role { get; set; }
    }
}