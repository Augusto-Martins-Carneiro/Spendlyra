using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// Only stores and finds data. It decides nothing.
public class TransactionRepository : ITransactionRepository
{
    // static so the list survives between requests.
    // This is the part that gets replaced by a database later.
    private static List<TransactionModel> _transactions = new List<TransactionModel>
    {
        new TransactionModel { Id = 1, Description = "Salário de setembro", Amount = 3200.00m, Type = TransactionType.Income,  Date = new DateTime(2026, 9, 5),  CategoryId = 1, AccountId = 2 },
        new TransactionModel { Id = 2, Description = "Mercado do mês",      Amount =  250.00m, Type = TransactionType.Expense, Date = new DateTime(2026, 9, 10), CategoryId = 3, AccountId = 2 },
        new TransactionModel { Id = 3, Description = "Combustível",         Amount =  180.00m, Type = TransactionType.Expense, Date = new DateTime(2026, 9, 12), CategoryId = 2, AccountId = 2 }
    };

    // The database would generate this. While the list is in
    // memory, the repository has to do it.
    private static int _nextId = 4;

    // Returns a copy of the list, not the list itself. Handing out
    // the real one would let anybody add or remove items without
    // going through this class.
    public List<TransactionModel> GetAll()
    {
        return new List<TransactionModel>(_transactions);
    }

    public List<TransactionModel> GetByAccount(int accountId)
    {
        List<TransactionModel> found = new List<TransactionModel>();

        foreach (var transaction in _transactions)
        {
            if (transaction.AccountId == accountId)
            {
                found.Add(transaction);
            }
        }

        return found;
    }

    public TransactionModel? GetById(int id)
    {
        foreach (var transaction in _transactions)
        {
            if (transaction.Id == id)
            {
                return transaction;
            }
        }

        // Not found. Returning null is what makes the Controller
        // able to answer 404.
        return null;
    }

    public TransactionModel Add(TransactionModel transaction)
    {
        transaction.Id = _nextId;
        _nextId = _nextId + 1;

        _transactions.Add(transaction);
        return transaction;
    }

    // The Id is never overwritten: it identifies the row, so
    // changing it would be creating a different transaction.
    public TransactionModel? Update(int id, TransactionModel transaction)
    {
        var existing = GetById(id);

        if (existing == null)
        {
            return null;
        }

        existing.Description = transaction.Description;
        existing.Amount = transaction.Amount;
        existing.Type = transaction.Type;
        existing.Date = transaction.Date;
        existing.CategoryId = transaction.CategoryId;
        existing.AccountId = transaction.AccountId;

        return existing;
    }

    public bool Delete(int id)
    {
        var transaction = GetById(id);

        if (transaction == null)
        {
            return false;
        }

        _transactions.Remove(transaction);
        return true;
    }
}
