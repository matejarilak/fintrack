using FinTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinTrack.Domain.Models
{
    public class Account
    {
        public int Id { get; private set; }

        public int UserId { get; private set; }
        public User User { get; private set; } = null!;

        public string Name { get; private set; }
        public AccountType Type { get; private set; }
        public decimal OpeningBalance { get; private set; }

        private Account()
        {
            Name = null!;
        }

        public Account(int userId, string name, AccountType type, decimal openingBalance)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);

            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            if (!Enum.IsDefined(type))
                throw new ArgumentException("Select an account type.", nameof(type));

            if (openingBalance < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(openingBalance), "The opening balance must be zero or greater.");

            if (decimal.Round(openingBalance, 2) != openingBalance)
                throw new ArgumentException(
                    "The opening balance must have at most two decimal places.",
                    nameof(openingBalance));

            UserId = userId;
            Name = name.Trim();
            Type = type;
            OpeningBalance = openingBalance;
        }
    }
}
