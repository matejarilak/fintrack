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
        public long OpeningBalanceInParas { get; private set; }

        private Account()
        {
            Name = null!;
        }

        public Account(int userId, string name, AccountType type, long openingBalanceInParas)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);

            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            if (!Enum.IsDefined(type))
                throw new ArgumentException("Select an account type.", nameof(type));

            if (openingBalanceInParas < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(openingBalanceInParas),
                    "The opening balance must be zero or greater.");

            UserId = userId;
            Name = name.Trim();
            Type = type;
            OpeningBalanceInParas = openingBalanceInParas;
        }
    }
}
