using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PersonalFinanceBudgeting.API.Models;
using PersonalFinanceBudgeting.Services;
using PersonalFinanceBudgeting.Models;
using PersonalFinanceBudgeting.Models.Account;
namespace PersonalFinanceBudgeting.API.Data
{
    public class AccountStore
    {
        public List<Account> Accounts = new List<Account>
{
    new Account
    {
        UserID = 1,
        AccountType = "Checking",
        Balance = 0
    },
    new Account
    {
        UserID = 2,
        AccountType = "Saving",
        Balance = 0
    }
};
    }
}