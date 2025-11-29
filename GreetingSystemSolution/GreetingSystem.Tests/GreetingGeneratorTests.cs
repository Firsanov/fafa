using GreetingSystem;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace GreetingSystem.Tests
{
    [TestClass]
    public class GreetingGeneratorTests
    {
        private Repository CreateRepository()
        {
            // тестовый репозиторий с неиспользуемым файлом
            return new Repository("test_data.json");
        }

        [TestMethod]
        public void GenerateGreeting_ChoosesTemplateAndWritesHistory()
        {
            var repo = CreateRepository();

            var person = new Person
            {
                Id = 1,
                FullName = "Иван Иванов",
                Gender = Gender.Male,
                BirthDate = DateTime.Today.AddYears(-20),
            };
            person.Hobbies.Add("программирование");
            repo.Data.Persons.Add(person);

            var occ = new Occasion { Id = 1, Name = "День рождения" };
            repo.Data.Occasions.Add(occ);

            var template = new Template
            {
                Id = 1,
                OccasionId = 1,
                Text = "Дорогой {Name}, тебе уже {Age}!",
                GenderRestriction = null,
                MinAge = null,
                MaxAge = null
            };
            repo.Data.Templates.Add(template);

            var generator = new GreetingGenerator(repo);

            string text = generator.GenerateGreeting(person, occ);

            Assert.IsTrue(text.Contains("Иван Иванов"));
            Assert.IsTrue(text.Contains(person.GetAge().ToString()));

            Assert.AreEqual(1, repo.Data.History.Count);
            var history = repo.Data.History.First();
            Assert.AreEqual(person.Id, history.PersonId);
            Assert.AreEqual(occ.Id, history.OccasionId);
            Assert.AreEqual(template.Id, history.TemplateId);
        }

        [TestMethod]
        public void GenerateGreeting_DoesNotRepeatTemplateForSamePerson()
        {
            var repo = CreateRepository();

            var person = new Person
            {
                Id = 1,
                FullName = "Иван Иванов",
                Gender = Gender.Male,
                BirthDate = DateTime.Today.AddYears(-25),
            };
            person.Hobbies.Add("спорт");
            repo.Data.Persons.Add(person);

            var occ = new Occasion { Id = 1, Name = "Новый год" };
            repo.Data.Occasions.Add(occ);

            var t1 = new Template
            {
                Id = 1,
                OccasionId = 1,
                Text = "Шаблон 1 для {Name}",
            };
            var t2 = new Template
            {
                Id = 2,
                OccasionId = 1,
                Text = "Шаблон 2 для {Name}",
            };
            repo.Data.Templates.Add(t1);
            repo.Data.Templates.Add(t2);

            var generator = new GreetingGenerator(repo);

            string text1 = generator.GenerateGreeting(person, occ);
            string text2 = generator.GenerateGreeting(person, occ);

            Assert.AreEqual(2, repo.Data.History.Count);

            var usedTemplates = repo.Data.History
                .Where(h => h.PersonId == person.Id && h.OccasionId == occ.Id)
                .Select(h => h.TemplateId)
                .Distinct()
                .ToList();

            Assert.AreEqual(2, usedTemplates.Count);
            Assert.AreNotEqual(text1, text2);
        }

        [TestMethod]
        public void GenerateGreeting_DifferentTemplatesForFriends()
        {
            var repo = CreateRepository();

            var personA = new Person
            {
                Id = 1,
                FullName = "Иван",
                Gender = Gender.Male,
                BirthDate = DateTime.Today.AddYears(-30)
            };
            var personB = new Person
            {
                Id = 2,
                FullName = "Пётр",
                Gender = Gender.Male,
                BirthDate = DateTime.Today.AddYears(-30)
            };

            personA.FriendIds.Add(personB.Id);
            personB.FriendIds.Add(personA.Id);

            repo.Data.Persons.Add(personA);
            repo.Data.Persons.Add(personB);

            var occ = new Occasion { Id = 1, Name = "День рождения" };
            repo.Data.Occasions.Add(occ);

            var t1 = new Template
            {
                Id = 1,
                OccasionId = 1,
                Text = "Шаблон 1",
            };
            var t2 = new Template
            {
                Id = 2,
                OccasionId = 1,
                Text = "Шаблон 2",
            };
            repo.Data.Templates.Add(t1);
            repo.Data.Templates.Add(t2);

            var generator = new GreetingGenerator(repo);

            string textA = generator.GenerateGreeting(personA, occ);
            string textB = generator.GenerateGreeting(personB, occ);

            var records = repo.Data.History
                .Where(h => h.OccasionId == occ.Id)
                .ToList();

            Assert.AreEqual(2, records.Count);
            Assert.AreNotEqual(records[0].TemplateId, records[1].TemplateId);
        }
    }
}
