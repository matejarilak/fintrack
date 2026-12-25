using System;
using System.Collections.Generic;
using System.Text;

namespace FinTrack.Domain.Models
{
    public sealed class Budget
    {
        public int Id { get; private set; }

        public int UserId { get; private set; }
        public User User { get; private set; } = null!;

        public int CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        public int Year { get; private set; }
        public int Month { get; private set; }
        public decimal Limit { get; private set; }

        private Budget()
        {
        }

        public Budget(int userId, int categoryId, int year, int month, decimal limit)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(userId), "Select a budget owner.");

            if (categoryId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(categoryId), "Select an expense category.");

            if (year is < 1 or > 9999)
                throw new ArgumentOutOfRangeException(
                    nameof(year), "The year must be between 1 and 9999.");

            if (month is < 1 or > 12)
                throw new ArgumentOutOfRangeException(
                    nameof(month), "The month must be between 1 and 12.");

            UserId = userId;
            CategoryId = categoryId;
            Year = year;
            Month = month;
            ChangeLimit(limit);
        }

        public void ChangeLimit(decimal limit)
        {
            if (limit <= 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(limit), "The budget limit must be greater than zero.");

            if (decimal.Round(limit, 2) != limit)
                throw new ArgumentException(
                    "The budget limit must have at most two decimal places.",
                    nameof(limit));

            Limit = limit;
        }
    }
}
