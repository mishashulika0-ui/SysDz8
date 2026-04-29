using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SysDz8
{
    class RecipeApp
    {
        public static void Run()
        {
            List<Recipe> books = new List<Recipe>();
            int newId = 1;
            string saveFile = "recipes.json";

            if (File.Exists(saveFile))
            {
                string json = File.ReadAllText(saveFile);
                var temp = JsonSerializer.Deserialize<List<Recipe>>(json);
                if (temp != null)
                {
                    books = temp;
                    if (books.Count > 0) newId = books.Max(x => x.Id) + 1;
                }
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== КНИГА РЕЦЕПТІВ ===");
                Console.WriteLine("1. Додати");
                Console.WriteLine("2. Видалити");
                Console.WriteLine("3. Редагувати");
                Console.WriteLine("4. Список");
                Console.WriteLine("5. Подивитись");
                Console.WriteLine("6. Назад");
                Console.Write("-> ");
                string cmd = Console.ReadLine();

                if (cmd == "1")
                {
                    Console.Clear();
                    Console.Write("Назва: ");
                    string name = Console.ReadLine();
                    Console.Write("Опис: ");
                    string desc = Console.ReadLine();

                    List<string> ingr = new List<string>();
                    Console.WriteLine("Інгредієнти (Enter - стоп):");
                    while (true)
                    {
                        Console.Write("> ");
                        string x = Console.ReadLine();
                        if (string.IsNullOrEmpty(x)) break;
                        ingr.Add(x);
                    }

                    Console.Write("Як готувати: ");
                    string instr = Console.ReadLine();

                    books.Add(new Recipe { Id = newId++, Name = name, Description = desc, Ingredients = ingr, Instructions = instr });
                    SaveRecipes(books, saveFile);
                    Console.WriteLine("Додано");
                    Console.ReadKey();
                }
                else if (cmd == "2")
                {
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());
                    var r = books.FirstOrDefault(x => x.Id == id);
                    if (r != null)
                    {
                        books.Remove(r);
                        SaveRecipes(books, saveFile);
                        Console.WriteLine("Видалено");
                    }
                    else Console.WriteLine("Нема");
                    Console.ReadKey();
                }
                else if (cmd == "3")
                {
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());
                    var r = books.FirstOrDefault(x => x.Id == id);
                    if (r == null)
                    {
                        Console.WriteLine("Нема");
                        Console.ReadKey();
                        continue;
                    }

                    Console.Write($"Назва ({r.Name}): ");
                    string name = Console.ReadLine();
                    if (!string.IsNullOrEmpty(name)) r.Name = name;

                    Console.Write($"Опис ({r.Description}): ");
                    string desc = Console.ReadLine();
                    if (!string.IsNullOrEmpty(desc)) r.Description = desc;

                    Console.WriteLine("Нові інгредієнти (Enter - пропустити):");
                    List<string> newIngr = new List<string>();
                    while (true)
                    {
                        Console.Write("> ");
                        string x = Console.ReadLine();
                        if (string.IsNullOrEmpty(x)) break;
                        newIngr.Add(x);
                    }
                    if (newIngr.Count > 0) r.Ingredients = newIngr;

                    Console.Write($"Інструкція ({r.Instructions}): ");
                    string instr = Console.ReadLine();
                    if (!string.IsNullOrEmpty(instr)) r.Instructions = instr;

                    SaveRecipes(books, saveFile);
                    Console.WriteLine("Змінено");
                    Console.ReadKey();
                }
                else if (cmd == "4")
                {
                    Console.Clear();
                    foreach (var r in books)
                        Console.WriteLine($"{r.Id}. {r.Name}");
                    Console.ReadKey();
                }
                else if (cmd == "5")
                {
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());
                    var r = books.FirstOrDefault(x => x.Id == id);
                    if (r == null)
                    {
                        Console.WriteLine("Нема");
                        Console.ReadKey();
                        continue;
                    }

                    Console.Clear();
                    Console.WriteLine($"{r.Name}");
                    Console.WriteLine(r.Description);
                    Console.WriteLine("\nІнгредієнти:");
                    foreach (var x in r.Ingredients)
                        Console.WriteLine($" - {x}");
                    Console.WriteLine($"\nІнструкція: {r.Instructions}");
                    Console.ReadKey();
                }
                else if (cmd == "6") break;
            }
        }

        static void SaveRecipes(List<Recipe> books, string file)
        {
            string json = JsonSerializer.Serialize(books);
            File.WriteAllText(file, json);
        }
    }

    class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Ingredients { get; set; } = new List<string>();
        public string Instructions { get; set; }
    }
}