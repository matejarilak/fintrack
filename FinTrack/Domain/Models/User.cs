using System;
using System.Collections.Generic;
using System.Text;

namespace FinTrack.Domain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public bool HasCategoryChanges { get; set; }
        public ICollection<Account> Accounts { get; } = new List<Account>();
        public ICollection<Category> Categories { get; }= new List<Category>();

        private User()
        {
            FirstName = null!;
            LastName = null!;
            Email = null!;
            PasswordHash = null!;
        }

        public User(string firstName, string lastName, string email, string passwordHash)
        {
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim().ToLowerInvariant();
            PasswordHash = passwordHash;
            CreatedAtUtc = DateTime.UtcNow;
        }
    }
}
