using System.Collections.Generic;

namespace GreetingSystem
{
    public class DataModel
    {
        public System.Collections.Generic.List<Employee> Employees { get; set; } = new();
        public System.Collections.Generic.List<Person> Persons { get; set; } = new();
        public System.Collections.Generic.List<Occasion> Occasions { get; set; } = new();
        public System.Collections.Generic.List<Template> Templates { get; set; } = new();
        public System.Collections.Generic.List<GreetingHistory> History { get; set; } = new();
    }
}
