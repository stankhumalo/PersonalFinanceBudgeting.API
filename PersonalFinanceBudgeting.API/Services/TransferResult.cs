using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PersonalFinanceBudgeting.API.Services
{
    public enum TransferResult
    {
        Success,
        InvalidAmount,
        InsufficientFunds
    }
}