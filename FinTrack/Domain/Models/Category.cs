using FinTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinTrack.Domain.Models
{
    public class Category
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public User User { get; private set; } = null!;

        public string Name { get; private set; }
        public CategoryType Type { get; private set; }

        private Category()
        {
            Name = null!;
        }

        public Category(int userId, string name, CategoryType type)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(userId), "Select a category owner.");

            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            if (!Enum.IsDefined(type))
                throw new ArgumentException("Select a category type.", nameof(type));

            UserId = userId;
            Name = name.Trim();
            Type = type;
        }
    }
}
