using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PersonalFinanceBudgeting.Models.Account;
using PersonalFinanceBudgeting.Models;
using PersonalFinanceBudgeting.Services;
using PersonalFinanceBudgeting.API.Services;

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
                Date = DateTime.Now,
                Payee = "User",
                Account = account.AccountType,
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
                Date = DateTime.Now,
                Payee = "User",
                Account = account.AccountType,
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
                Date = DateTime.Now,
                Payee = destinationAccount.AccountType,
                Account = sourceAccount.AccountType,
                Description = "Transfer Out"
            };

            Transaction destinationTransaction = new Transaction
            {
                Amount = amount,
                Date = DateTime.Now,
                Payee = sourceAccount.AccountType,
                Account = destinationAccount.AccountType,
                Description = "Transfer In"
            };

            sourceAccount.Transactions.Add(sourceTransaction);
            destinationAccount.Transactions.Add(destinationTransaction);

            return TransferResult.Success;
        }


    }
}
