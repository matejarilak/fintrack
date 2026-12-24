using System;
using System.Collections.Generic;
using System.Text;

namespace FinTrack.Domain.Models
{
    public abstract class Transaction
    {
        public int Id { get; private set; }

        public int UserId { get; private set; }
        public User User { get; private set; } = null!;

        public int AccountId { get; private set; }
        public Account Account { get; private set; } = null!;

        public long AmountInParas { get; private set; }
        public DateOnly Date { get; private set; }
        public string? Description { get; private set; }

        protected Transaction()
        {
        }

        protected Transaction(
            int userId,
            int accountId,
            long amountInParas,
            DateOnly date,
            string? description)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(userId), "Select a transaction owner.");

            if (accountId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(accountId), "Select an account.");

            if (amountInParas <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(amountInParas), "The amount must be greater than zero.");

            if (date > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentOutOfRangeException(
                    nameof(date), "The transaction date cannot be in the future.");

            UserId = userId;
            AccountId = accountId;
            AmountInParas = amountInParas;
            Date = date;
            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();
        }

        public abstract long GetBalanceImpactInParas(int accountId);
    }
}
