using System;

namespace GreetingSystem
{
    public class GreetingHistory
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public int OccasionId { get; set; }
        public int TemplateId { get; set; }
        public DateTime DateSent { get; set; }

        public override string ToString()
        {
            return $"{Id}: Person={PersonId}, Occasion={OccasionId}, Template={TemplateId}, {DateSent:g}";
        }
    }
}
