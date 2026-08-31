using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceBudgeting.Models;
using PersonalFinanceBudgeting.Services;
using PersonalFinanceBudgeting.API.Models;
using PersonalFinanceBudgeting.API.Data;
using PersonalFinanceBudgeting.API.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace PersonalFinanceBudgeting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly AccountService _accountService;
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context, AccountService accountService)
        {
            _context = context;
            _accountService = accountService;

        }

        private Account? FindAccount(int id)
        {
            return _context.Accounts
                .FirstOrDefault(account => account.UserID == id);
        }

        [HttpGet]
        public List<Account> GetAccount()
        {
            return _context.Accounts
                .OrderBy(account => account.AccountType == "Checking" ? 0 : 1)
                .ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Account> GetUserID(int id)
        {

            Account? account = FindAccount(id);

            if (account == null)
            {
                return NotFound();
            }

            return account;
        }

        [HttpPost("{id}/deposit")]
        public ActionResult<Account> DepositAmount(int id, DepositRequest request)
        {
            Account? account = FindAccount(id);
            if (account == null)
            {
                return NotFound();
            }

            DepositResult result = _accountService.Deposit(account, request.Amount);

            switch (result)
            {
                case DepositResult.Success:
                    _context.SaveChanges();

                    return account;

                case DepositResult.InvalidAmount:
                    return BadRequest("Invalid Amount");
            }
            return account;
        }

        [HttpPost("{id}/withdraw")]
        public ActionResult<Account> WithdrawAmount(int id, WithdrawRequest request)
        {
            Account? account = FindAccount(id);
            if (account == null)
            {
                return NotFound();
            }

            WithdrawResult result = _accountService.Withdraw(account, request.Amount);

            switch (result)
            {
                case WithdrawResult.Success:
                    _context.SaveChanges();
                    return account;

                case WithdrawResult.InvalidAmount:
                    return BadRequest("Invalid Amount");

                case WithdrawResult.InsufficientFunds:
                    return BadRequest("Insufficient Funds");
            }
            return account;
        }

        [HttpPost("{id}/transfer/{id2}")]
        public ActionResult<decimal> TransferAmount(int id, int id2, TransferRequest request)
        {

            Account? account1 = FindAccount(id);
            Account? account2 = FindAccount(id2);

            if (account1 == null || account2 == null)
            {
                return NotFound();
            }

            TransferResult result = _accountService.Transfer(account1, account2, request.Amount);

            switch (result)
            {
                case TransferResult.Success:
                    _context.SaveChanges();
                    return request.Amount;

                case TransferResult.InvalidAmount:
                    return BadRequest("Invalid Input");

                case TransferResult.InsufficientFunds:
                    return BadRequest("Insufficient Funds");

            }

            return BadRequest();
        }

        [HttpGet("{id}/transactions")]
        public ActionResult<List<TransactionResponse>> GetTransactions(int id)
        {
            Account? account = FindAccount(id);

            if (account == null)
            {
                return NotFound();
            }

            List<TransactionResponse> transactions = _context.Transactions
                .Where(transaction => transaction.AccountID == account.AccountID)
                .Select(transaction => new TransactionResponse
                {
                    TransactionID = transaction.TransactionID,
                    Amount = transaction.Amount,
                    Date = transaction.Date,
                    Payee = transaction.Payee,
                    Description = transaction.Description,
                    AccountID = transaction.AccountID,
                    AccountType = account.AccountType
                })
                .ToList();

            return transactions;
        }
    }
}