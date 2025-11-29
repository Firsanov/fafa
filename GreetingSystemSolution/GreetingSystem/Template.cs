namespace GreetingSystem
{
    public class Template
    {
        public int Id { get; set; }
        public int OccasionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public Gender? GenderRestriction { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }

        public bool IsApplicable(Person person)
        {
            int age = person.GetAge();

            if (GenderRestriction.HasValue && GenderRestriction.Value != Gender.Unknown &&
                person.Gender != GenderRestriction.Value)
            {
                return false;
            }

            if (MinAge.HasValue && age < MinAge.Value) return false;
            if (MaxAge.HasValue && age > MaxAge.Value) return false;

            return true;
        }

        public override string ToString()
        {
            string genderInfo = GenderRestriction.HasValue ? GenderRestriction.Value.ToString() : "любой пол";
            string ageInfo = $"{MinAge?.ToString() ?? "-"}..{MaxAge?.ToString() ?? "-"}";
            return $"{Id}: [{OccasionId}] {Text} (пол: {genderInfo}, возраст: {ageInfo})";
        }
    }
}
