using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GreetingSystem
{
    public class Repository
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options =
            new JsonSerializerOptions { WriteIndented = true };

        public DataModel Data { get; private set; } = new DataModel();

        public Repository(string filePath)
        {
            _filePath = filePath;
        }

        public void LoadData()
        {
            if (!File.Exists(_filePath))
            {
                SeedDefaults();
                SaveData();
                return;
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                var loaded = JsonSerializer.Deserialize<DataModel>(json, _options);
                if (loaded != null)
                {
                    Data = loaded;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки данных: " + ex.Message);
                SeedDefaults();
            }
        }

        public void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(Data, _options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка сохранения данных: " + ex.Message);
            }
        }

        private void SeedDefaults()
        {
            Data.Employees.Add(new Employee
            {
                Login = "admin",
                Password = "admin"
            });

            Data.Occasions.Add(new Occasion { Id = 1, Name = "День рождения" });
            Data.Occasions.Add(new Occasion { Id = 2, Name = "Новый год" });

            Data.Templates.Add(new Template
            {
                Id = 1,
                OccasionId = 1,
                Text = "Дорогой(ая) {Name}! Поздравляю с {Occasion}! Желаю тебе, чтобы {Hobby} приносило только радость!",
                GenderRestriction = null,
                MinAge = null,
                MaxAge = null
            });

            Data.Templates.Add(new Template
            {
                Id = 2,
                OccasionId = 2,
                Text = "{Name}, с наступающим {Occasion}! Пусть в новом году у тебя будет больше времени на {Hobby}.",
                GenderRestriction = null,
                MinAge = 18,
                MaxAge = null
            });
        }

        public int GetNextPersonId() =>
            (Data.Persons.Any() ? Data.Persons.Max(p => p.Id) : 0) + 1;

        public int GetNextTemplateId() =>
            (Data.Templates.Any() ? Data.Templates.Max(t => t.Id) : 0) + 1;

        public int GetNextHistoryId() =>
            (Data.History.Any() ? Data.History.Max(h => h.Id) : 0) + 1;
    }
}
