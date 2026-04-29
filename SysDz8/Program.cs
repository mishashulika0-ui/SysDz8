namespace SysDz8
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Облік витрат");
                Console.WriteLine("2. Книга рецептів");
                Console.WriteLine("3. Фільми та актори");
                Console.WriteLine("4. Вихід");
                Console.WriteLine();
                string cmd = Console.ReadLine();

                if (cmd == "1") ExpenseApp.Run();
                else if (cmd == "2") RecipeApp.Run();
                else if (cmd == "3") FilmApp.Run();
                else if (cmd == "4") break;
            }
        }
    }
}