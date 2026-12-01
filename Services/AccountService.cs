using SpendlyraApi.Repositories;
using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accounts;
    private readonly ITransactionRepository _transactions;

    public AccountService(IAccountRepository accounts, ITransactionRepository transactions)
    {
        _accounts = accounts;
        _transactions = transactions;
    }

    public List<AccountModel> GetAll()
    {
        return _accounts.GetAll();
    }

    public AccountModel? GetById(int id)
    {
        return _accounts.GetById(id);
    }

    public AccountModel? Create(AccountModel account, out string error)
    {
        if (IsValid(account, out error) == false)
        {
            return null;
        }

        return _accounts.Add(account);
    }

    public AccountModel? Update(int id, AccountModel account, out string error)
    {
        if (IsValid(account, out error) == false)
        {
            return null;
        }

        var updated = _accounts.Update(id, account);

        if (updated == null)
        {
            error = "Account not found.";
        }

        return updated;
    }

    // Deleting an account that transactions still point to would
    // leave those transactions pointing at nothing, and their money
    // would vanish from every balance.
    public bool Delete(int id, out string error)
    {
        foreach (var transaction in _transactions.GetAll())
        {
            if (transaction.AccountId == id)
            {
                error = "This account is used by transactions and cannot be deleted.";
                return false;
            }
        }

        error = "";
        return _accounts.Delete(id);
    }

    // This is why the model stores InitialBalance and not the
    // current one: the balance is calculated here, every time it
    // is asked for, so it can never go out of sync.
    public decimal? GetBalance(int accountId)
    {
        var account = _accounts.GetById(accountId);

        if (account == null)
        {
            return null;
        }

        // Start from where the account began, then walk through
        // every transaction adding or subtracting.
        decimal balance = account.InitialBalance;

        foreach (var transaction in _transactions.GetByAccount(accountId))
        {
            // Both types are named on purpose. A plain "else" would
            // count anything unrecognised as an expense, which is
            // how the balance and the budget report could disagree.
            if (transaction.Type == TransactionType.Income)
            {
                balance = balance + transaction.Amount;
            }
            else if (transaction.Type == TransactionType.Expense)
            {
                balance = balance - transaction.Amount;
            }
        }

        return balance;
    }

    private bool IsValid(AccountModel account, out string error)
    {
        if (account.Name == null || account.Name.Trim() == "")
        {
            error = "Account name is required.";
            return false;
        }

        // InitialBalance is allowed to be negative: a bank account
        // can legitimately start overdrawn.

        error = "";
        return true;
    }
}
