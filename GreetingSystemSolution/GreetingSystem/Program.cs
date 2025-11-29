using System;

namespace GreetingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var repository = new Repository("data.json");
            repository.LoadData();

            var authorization = new Authorization(repository);
            var generator = new GreetingGenerator(repository);
            var menu = new Menu(repository, authorization, generator);

            menu.Run();

            repository.SaveData();
            Console.WriteLine("Данные сохранены. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
