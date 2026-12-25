using System;
using System.Collections.Generic;
using System.Text;

namespace FinTrack.Domain.Models
{
    public sealed class ExpenseTransaction : Transaction
    {
        public int CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        private ExpenseTransaction()
        {
        }

        public ExpenseTransaction(
            int userId,
            int accountId,
            int categoryId,
            decimal amount,
            DateOnly date,
            string? description = null)
            : base(userId, accountId, amount, date, description)
        {
            if (categoryId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(categoryId), "Select an expense category.");

            CategoryId = categoryId;
        }

        public override decimal GetBalanceImpact(int accountId)
        {
            return accountId == AccountId ? -Amount : 0m;
        }
    }
}
