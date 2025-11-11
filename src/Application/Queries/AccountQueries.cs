using System;
using BettingSystem.Application.CQRS;

namespace BettingSystem.Application.Queries
{
    /// <summary>
    /// Queries for Account data retrieval.
    /// </summary>

    public class GetAccountBalanceQuery : IQuery<decimal>
    {
        public Guid AccountId { get; set; }

        public GetAccountBalanceQuery(Guid accountId)
        {
            AccountId = accountId;
        }
    }

    public class AccountDetailDto
    {
        public Guid AccountId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public class GetAccountDetailsQuery : IQuery<AccountDetailDto>
    {
        public Guid AccountId { get; set; }

        public GetAccountDetailsQuery(Guid accountId)
        {
            AccountId = accountId;
        }
    }
}
