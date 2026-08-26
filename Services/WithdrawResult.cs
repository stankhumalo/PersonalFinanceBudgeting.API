using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PersonalFinanceBudgeting.API.Services
{
         public enum WithdrawResult
        {
            Success,
            InvalidAmount,
            InsufficientFunds
        }
}