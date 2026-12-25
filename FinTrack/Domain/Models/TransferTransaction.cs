using System;
using System.Collections.Generic;
using System.Text;

namespace FinTrack.Domain.Models
{
    public sealed class TransferTransaction : Transaction
    {
        public int DestinationAccountId { get; private set; }
        public Account DestinationAccount { get; private set; } = null!;

        private TransferTransaction()
        {
        }

        public TransferTransaction(
            int userId,
            int accountId,
            int destinationAccountId,
            decimal amount,
            DateOnly date,
            string? description = null)
            : base(userId, accountId, amount, date, description)
        {
            if (destinationAccountId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(destinationAccountId), "Select a destination account.");

            if (destinationAccountId == accountId)
                throw new ArgumentException(
                    "The source and destination accounts must be different.",
                    nameof(destinationAccountId));

            DestinationAccountId = destinationAccountId;
        }

        public override decimal GetBalanceImpact(int accountId)
        {
            if (accountId == AccountId)
                return -Amount;

            if (accountId == DestinationAccountId)
                return Amount;

            return 0m;
        }
    }
}
