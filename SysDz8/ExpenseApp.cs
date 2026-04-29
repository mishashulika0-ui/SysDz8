using System;
using System.Collections.Generic;
using System.Linq;

namespace SysDz8
{
    class ExpenseApp
    {
        public static void Run()
        {
            List<Expense> list = new List<Expense>();
            int newId = 1;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Додати");
                Console.WriteLine("2. Видалити");
                Console.WriteLine("3. Список");
                Console.WriteLine("4. Сума");
                Console.WriteLine("5. Назад");
                Console.Write("-> ");
                string cmd = Console.ReadLine();

                if (cmd == "1")
                {
                    Console.Clear();
                    Console.Write("Назва: ");
                    string name = Console.ReadLine();
                    Console.Write("Сума: ");
                    decimal money = decimal.Parse(Console.ReadLine());
                    Console.Write("Категорія: ");
                    string cat = Console.ReadLine();
                    list.Add(new Expense { Id = newId++, Name = name, Amount = money, Date = DateTime.Now, Category = cat });
                    Console.WriteLine("Додано");
                    Console.ReadKey();
                }
                else if (cmd == "2")
                {
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());
                    var ex = list.FirstOrDefault(e => e.Id == id);
                    if (ex != null)
                    {
                        list.Remove(ex);
                        Console.WriteLine("Видалено");
                    }
                    else Console.WriteLine("Не існує");
                    Console.ReadKey();
                }
                else if (cmd == "3")
                {
                    Console.Clear();
                    foreach (var e in list)
                        Console.WriteLine($"{e.Id}. {e.Name} - {e.Amount} ({e.Date:dd.MM.yyyy}) [{e.Category}]");
                    Console.ReadKey();
                }
                else if (cmd == "4")
                {
                    decimal total = 0;
                    foreach (var e in list) total += e.Amount;
                    Console.Clear();
                    Console.WriteLine($"Сума: {total}");
                    Console.ReadKey();
                }
                else if (cmd == "5") break;
            }
        }
    }

    class Expense
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
    }
}