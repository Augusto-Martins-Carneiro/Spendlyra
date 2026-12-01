using SpendlyraApi.Repositories;
using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Services;

// The business rules live here. This layer does not know what
// HTTP is and does not know what a database is.
public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactions;
    private readonly ICategoryRepository _categories;
    private readonly IAccountRepository _accounts;

    // The repositories arrive through the constructor
    // (dependency injection), always as interfaces.
    public TransactionService(
        ITransactionRepository transactions,
        ICategoryRepository categories,
        IAccountRepository accounts)
    {
        _transactions = transactions;
        _categories = categories;
        _accounts = accounts;
    }

    public List<TransactionModel> GetAll()
    {
        return _transactions.GetAll();
    }

    public TransactionModel? GetById(int id)
    {
        return _transactions.GetById(id);
    }

    public TransactionModel? Create(TransactionModel transaction, out string error)
    {
        FillDefaults(transaction);

        if (IsValid(transaction, out error) == false)
        {
            return null;
        }

        return _transactions.Add(transaction);
    }

    public TransactionModel? Update(int id, TransactionModel transaction, out string error)
    {
        FillDefaults(transaction);

        if (IsValid(transaction, out error) == false)
        {
            return null;
        }

        var updated = _transactions.Update(id, transaction);

        // Null here means the id does not exist. Filling the error
        // keeps the promise: when this method returns null, the
        // reason always comes with it.
        if (updated == null)
        {
            error = "Transaction not found.";
        }

        return updated;
    }

    public bool Delete(int id)
    {
        return _transactions.Delete(id);
    }

    // A transaction with no date sent means it happened today.
    // DateTime.MinValue is what an unfilled DateTime holds.
    private void FillDefaults(TransactionModel transaction)
    {
        if (transaction.Date == DateTime.MinValue)
        {
            transaction.Date = DateTime.Today;
        }
    }

    // One place for the rules, used by Create and Update alike.
    // If a rule changes, it changes here and nowhere else.
    private bool IsValid(TransactionModel transaction, out string error)
    {
        // Amount is always positive: the sign comes from Type.
        if (transaction.Amount <= 0)
        {
            error = "Amount must be greater than zero.";
            return false;
        }

        // The enum only has 1 and 2, but JSON can send anything.
        // A body with no "type" arrives here as 0, and without this
        // check it would be saved and counted as an expense.
        if (transaction.Type != TransactionType.Income
            && transaction.Type != TransactionType.Expense)
        {
            error = "Type must be 1 (Income) or 2 (Expense).";
            return false;
        }

        // Null catches a JSON that sent "description": null,
        // and Trim catches one that sent only spaces.
        if (transaction.Description == null || transaction.Description.Trim() == "")
        {
            error = "Description is required.";
            return false;
        }

        // A transaction pointing at a category or an account that
        // does not exist would break every report later.
        if (_categories.GetById(transaction.CategoryId) == null)
        {
            error = "Category not found.";
            return false;
        }

        if (_accounts.GetById(transaction.AccountId) == null)
        {
            error = "Account not found.";
            return false;
        }

        error = "";
        return true;
    }
}
