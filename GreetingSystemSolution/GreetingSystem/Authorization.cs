using System;
using System.Linq;

namespace GreetingSystem
{
    public class Authorization
    {
        private readonly Repository _repository;

        public Authorization(Repository repository)
        {
            _repository = repository;
        }

        public Employee? Auto()
        {
            Console.Write("Логин: ");
            string login = Console.ReadLine() ?? string.Empty;
            Console.Write("Пароль: ");
            string password = ReadPassword();

            var employee = _repository.Data.Employees
                .FirstOrDefault(e => e.Login == login && e.Password == password);

            if (employee == null)
            {
                Console.WriteLine("Неверный логин или пароль.");
                return null;
            }

            Console.WriteLine("Успешная авторизация.");
            return employee;
        }

        public void NewEmployee()
        {
            Console.Write("Новый логин: ");
            string login = Console.ReadLine() ?? string.Empty;

            if (_repository.Data.Employees.Any(e => e.Login == login))
            {
                Console.WriteLine("Пользователь с таким логином уже существует.");
                return;
            }

            Console.Write("Пароль: ");
            string password = ReadPassword();

            _repository.Data.Employees.Add(new Employee
            {
                Login = login,
                Password = password
            });

            Console.WriteLine("Пользователь добавлен.");
        }

        private static string ReadPassword()
        {
            string password = string.Empty;
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write(" ");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
    }
}
