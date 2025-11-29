using System;
using System.Linq;

namespace GreetingSystem
{
    public class GreetingGenerator
    {
        private readonly Repository _repository;
        private readonly Random _random = new Random();

        public GreetingGenerator(Repository repository)
        {
            _repository = repository;
        }

        public string GenerateGreeting(Person person, Occasion occasion)
        {
            var templates = _repository.Data.Templates
                .Where(t => t.OccasionId == occasion.Id)
                .Where(t => t.IsApplicable(person))
                .ToList();

            if (!templates.Any())
                return "Подходящие шаблоны не найдены.";

            var usedTemplateIdsForPerson = _repository.Data.History
                .Where(h => h.PersonId == person.Id && h.OccasionId == occasion.Id)
                .Select(h => h.TemplateId)
                .ToHashSet();

            var friendIds = person.FriendIds.ToHashSet();
            var usedForFriends = _repository.Data.History
                .Where(h => friendIds.Contains(h.PersonId) && h.OccasionId == occasion.Id)
                .Select(h => h.TemplateId)
                .ToHashSet();

            var candidateTemplates = templates
                .Where(t => !usedTemplateIdsForPerson.Contains(t.Id))
                .Where(t => !usedForFriends.Contains(t.Id))
                .ToList();

            if (!candidateTemplates.Any())
            {
                candidateTemplates = templates
                    .Where(t => !usedTemplateIdsForPerson.Contains(t.Id))
                    .ToList();

                if (!candidateTemplates.Any())
                    candidateTemplates = templates;
            }

            var selected = candidateTemplates[_random.Next(candidateTemplates.Count)];

            string hobby = person.Hobbies.FirstOrDefault() ?? "твое любимое дело";

            string text = selected.Text
                .Replace("{Name}", person.FullName)
                .Replace("{Age}", person.GetAge().ToString())
                .Replace("{Occasion}", occasion.Name)
                .Replace("{Hobby}", hobby);

            _repository.Data.History.Add(new GreetingHistory
            {
                Id = _repository.GetNextHistoryId(),
                PersonId = person.Id,
                OccasionId = occasion.Id,
                TemplateId = selected.Id,
                DateSent = DateTime.Now
            });

            return text;
        }
    }
}
