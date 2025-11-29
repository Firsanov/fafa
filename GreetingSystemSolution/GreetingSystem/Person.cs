using System;
using System.Collections.Generic;

namespace GreetingSystem
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public List<string> Hobbies { get; set; } = new List<string>();
        public List<int> FriendIds { get; set; } = new List<int>();

        public int GetAge()
        {
            if (BirthDate == DateTime.MinValue) return 0;
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate > today.AddYears(-age)) age--;
            return age;
        }

        public override string ToString()
        {
            return $"{Id}: {FullName}, {GetAge()} лет, {Gender}, хобби: {string.Join(", ", Hobbies)}";
        }
    }
}
