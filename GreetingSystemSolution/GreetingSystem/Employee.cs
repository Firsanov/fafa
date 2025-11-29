using System;

namespace GreetingSystem
{
    public class Employee
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string GenerateNewPassword()
        {
            var guid = Guid.NewGuid().ToString("N");
            Password = guid.Substring(0, 8);
            return Password;
        }
    }
}
