using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PersonalFinanceBudgeting.Models;
using PersonalFinanceBudgeting.Services;
using PersonalFinanceBudgeting.API.Services;
using PersonalFinanceBudgeting.API.Data;



namespace PersonalFinanceBudgeting.Services
{
    public class AccountService
    {

        public DepositResult Deposit(Account account, decimal amount)
        {
            if (amount <= 0)
            {
                return DepositResult.InvalidAmount;
            }

            account.Balance += amount;

            Transaction transaction = new Transaction
            {
                Amount = amount,
                Date = DateTime.UtcNow,
                Payee = "User",
                Account = account,
                Description = "Deposit"
            };

            account.Transactions.Add(transaction);

            return DepositResult.Success;

        }

        public WithdrawResult Withdraw(Account account, decimal amount)
        {
            if (amount <= 0)
            {
                return WithdrawResult.InvalidAmount;
            }

            if (amount > account.Balance)
            {
                return WithdrawResult.InsufficientFunds;
            }

            account.Balance -= amount;

            Transaction transaction = new Transaction
            {
                Amount = amount,
                Date = DateTime.UtcNow,
                Payee = "User",
                Account = account,
                Description = "Withdrawal"
            };

            account.Transactions.Add(transaction);

            return WithdrawResult.Success;
        }

        public TransferResult Transfer(
            Account sourceAccount,
            Account destinationAccount,
            decimal amount)
        {
            if (amount <= 0)
            {
                return TransferResult.InvalidAmount;
            }

            if (amount > sourceAccount.Balance)
            {
                return TransferResult.InsufficientFunds;
            }

            sourceAccount.Balance -= amount;
            destinationAccount.Balance += amount;

            Transaction sourceTransaction = new Transaction
            {
                Amount = amount,
                Date = DateTime.UtcNow,
                Payee = destinationAccount.AccountType,
                Account = sourceAccount,
                Description = "Transfer Out"
            };

            Transaction destinationTransaction = new Transaction
            {
                Amount = amount,
                Date = DateTime.UtcNow,
                Payee = sourceAccount.AccountType,
                Account = destinationAccount,
                Description = "Transfer In"
            };

            sourceAccount.Transactions.Add(sourceTransaction);
            destinationAccount.Transactions.Add(destinationTransaction);

            return TransferResult.Success;
        }


    }
}
