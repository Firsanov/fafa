using System;
using System.Linq;

namespace GreetingSystem
{
    public class Menu
    {
        private readonly Repository _repository;
        private readonly Authorization _authorization;
        private readonly GreetingGenerator _generator;

        public Menu(Repository repository, Authorization authorization, GreetingGenerator generator)
        {
            _repository = repository;
            _authorization = authorization;
            _generator = generator;
        }

        public void Run()
        {
            Employee? currentUser = null;

            while (currentUser == null)
            {
                Console.Clear();
                Console.WriteLine("=== Автоматизированная система поздравлений ===");
                Console.WriteLine("1. Войти");
                Console.WriteLine("2. Регистрация нового пользователя");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        currentUser = _authorization.Auto();
                        break;
                    case "2":
                        _authorization.NewEmployee();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }

                if (currentUser == null)
                {
                    Console.WriteLine("Нажмите любую клавишу...");
                    Console.ReadKey();
                }
            }

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Главное меню ===");
                Console.WriteLine("1. Управление контактами");
                Console.WriteLine("2. Управление шаблонами");
                Console.WriteLine("3. Генерация поздравления");
                Console.WriteLine("4. Просмотр истории");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ContactsMenu();
                        break;
                    case "2":
                        TemplatesMenu();
                        break;
                    case "3":
                        GenerateGreetingMenu();
                        break;
                    case "4":
                        ShowHistory();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Pause();
                        break;
                }
            }
        }

        private void ContactsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== Контакты ===");
                Console.WriteLine("1. Просмотр контактов");
                Console.WriteLine("2. Добавить контакт");
                Console.WriteLine("3. Добавить друга к контакту");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ListPersons();
                        break;
                    case "2":
                        AddPerson();
                        break;
                    case "3":
                        AddFriend();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Pause();
                        break;
                }
            }
        }

        private void TemplatesMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== Шаблоны ===");
                Console.WriteLine("1. Просмотр шаблонов");
                Console.WriteLine("2. Добавить шаблон");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ListTemplates();
                        break;
                    case "2":
                        AddTemplate();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Pause();
                        break;
                }
            }
        }

        private void GenerateGreetingMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Генерация поздравления ===");

            var person = SelectPerson();
            if (person == null) return;

            var occasion = SelectOccasion();
            if (occasion == null) return;

            var text = _generator.GenerateGreeting(person, occasion);
            Console.WriteLine();
            Console.WriteLine("Сгенерированное поздравление:");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine(text);
            Console.WriteLine("-----------------------------------");

            Pause();
        }

        private void ShowHistory()
        {
            Console.Clear();
            Console.WriteLine("=== История поздравлений ===");

            foreach (var h in _repository.Data.History.OrderBy(h => h.DateSent))
            {
                Console.WriteLine(h);
            }

            Pause();
        }

        private void ListPersons()
        {
            Console.Clear();
            Console.WriteLine("=== Список контактов ===");
            foreach (var p in _repository.Data.Persons)
            {
                Console.WriteLine(p);
            }
            Pause();
        }

        private void AddPerson()
        {
            Console.Clear();
            Console.WriteLine("=== Новый контакт ===");

            var p = new Person();
            p.Id = _repository.GetNextPersonId();

            Console.Write("ФИО: ");
            p.FullName = Console.ReadLine() ?? string.Empty;

            Console.Write("Пол (1-мужчина, 2-женщина, 0-не указан): ");
            if (int.TryParse(Console.ReadLine(), out int g) && Enum.IsDefined(typeof(Gender), g))
                p.Gender = (Gender)g;
            else
                p.Gender = Gender.Unknown;

            Console.Write("Дата рождения (дд.мм.гггг) или пусто: ");
            string? dateStr = Console.ReadLine();
            if (DateTime.TryParse(dateStr, out DateTime birth))
                p.BirthDate = birth;

            Console.Write("Хобби через запятую (можно пусто): ");
            string? hobbiesStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(hobbiesStr))
            {
                p.Hobbies = hobbiesStr.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(h => h.Trim())
                    .ToList();
            }

            _repository.Data.Persons.Add(p);
            Console.WriteLine("Контакт добавлен.");
            Pause();
        }

        private void AddFriend()
        {
            Console.Clear();
            Console.WriteLine("=== Добавление друга ===");

            var person = SelectPerson();
            if (person == null) return;

            Console.WriteLine("Выберите друга:");
            var friend = SelectPerson();
            if (friend == null) return;

            if (friend.Id == person.Id)
            {
                Console.WriteLine("Нельзя добавить самого себя.");
            }
            else
            {
                if (!person.FriendIds.Contains(friend.Id))
                    person.FriendIds.Add(friend.Id);
                if (!friend.FriendIds.Contains(person.Id))
                    friend.FriendIds.Add(person.Id);

                Console.WriteLine("Знакомство сохранено.");
            }

            Pause();
        }

        private Person? SelectPerson()
        {
            if (!_repository.Data.Persons.Any())
            {
                Console.WriteLine("Список контактов пуст.");
                Pause();
                return null;
            }

            foreach (var p in _repository.Data.Persons)
                Console.WriteLine(p);

            Console.Write("Введите Id контакта: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var person = _repository.Data.Persons.FirstOrDefault(p => p.Id == id);
                if (person != null) return person;
            }

            Console.WriteLine("Контакт не найден.");
            Pause();
            return null;
        }

        private void ListTemplates()
        {
            Console.Clear();
            Console.WriteLine("=== Список шаблонов ===");
            foreach (var t in _repository.Data.Templates)
            {
                Console.WriteLine(t);
            }
            Pause();
        }

        private void AddTemplate()
        {
            Console.Clear();
            Console.WriteLine("=== Новый шаблон ===");

            var t = new Template();
            t.Id = _repository.GetNextTemplateId();

            var occasion = SelectOccasion();
            if (occasion == null) return;
            t.OccasionId = occasion.Id;

            Console.WriteLine("Введите текст шаблона.");
            Console.WriteLine("Допустимые плейсхолдеры: {Name}, {Age}, {Occasion}, {Hobby}");
            Console.Write("Текст: ");
            t.Text = Console.ReadLine() ?? string.Empty;

            Console.Write("Ограничение по полу (1-мужчина, 2-женщина, 0-нет): ");
            if (int.TryParse(Console.ReadLine(), out int g))
            {
                if (g == 0)
                    t.GenderRestriction = null;
                else if (Enum.IsDefined(typeof(Gender), g))
                    t.GenderRestriction = (Gender)g;
            }

            Console.Write("Минимальный возраст (или пусто): ");
            string? minStr = Console.ReadLine();
            if (int.TryParse(minStr, out int min)) t.MinAge = min;

            Console.Write("Максимальный возраст (или пусто): ");
            string? maxStr = Console.ReadLine();
            if (int.TryParse(maxStr, out int max)) t.MaxAge = max;

            _repository.Data.Templates.Add(t);
            Console.WriteLine("Шаблон добавлен.");
            Pause();
        }

        private Occasion? SelectOccasion()
        {
            Console.WriteLine("Доступные события:");
            foreach (var o in _repository.Data.Occasions)
                Console.WriteLine(o);

            Console.Write("Введите Id события: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var occasion = _repository.Data.Occasions.FirstOrDefault(o => o.Id == id);
                if (occasion != null) return occasion;
            }

            Console.WriteLine("Событие не найдено.");
            Pause();
            return null;
        }

        private static void Pause()
        {
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
