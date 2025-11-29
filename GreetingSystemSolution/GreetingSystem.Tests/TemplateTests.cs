using GreetingSystem;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace GreetingSystem.Tests
{
    [TestClass]
    public class TemplateTests
    {
        [TestMethod]
        public void IsApplicable_ReturnsTrue_WhenGenderAndAgeMatch()
        {
            var person = new Person
            {
                FullName = "Иван Иванов",
                Gender = Gender.Male,
                BirthDate = DateTime.Today.AddYears(-25)
            };

            var template = new Template
            {
                GenderRestriction = Gender.Male,
                MinAge = 18,
                MaxAge = 30
            };

            bool result = template.IsApplicable(person);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsApplicable_ReturnsFalse_WhenGenderDoesNotMatch()
        {
            var person = new Person
            {
                FullName = "Мария Петрова",
                Gender = Gender.Female,
                BirthDate = DateTime.Today.AddYears(-25)
            };

            var template = new Template
            {
                GenderRestriction = Gender.Male,
                MinAge = 18,
                MaxAge = 30
            };

            bool result = template.IsApplicable(person);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsApplicable_ReturnsFalse_WhenAgeIsOutOfRange()
        {
            var person = new Person
            {
                FullName = "Иван Иванов",
                Gender = Gender.Male,
                BirthDate = DateTime.Today.AddYears(-40)
            };

            var template = new Template
            {
                GenderRestriction = null,
                MinAge = 18,
                MaxAge = 30
            };

            bool result = template.IsApplicable(person);

            Assert.IsFalse(result);
        }
    }
}
