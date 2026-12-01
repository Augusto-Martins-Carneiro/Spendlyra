using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// Same shape as TransactionRepository: stores and finds, decides
// nothing. The comments on the decisions are over there.
public class AccountRepository : IAccountRepository
{
    private static List<AccountModel> _accounts = new List<AccountModel>
    {
        new AccountModel { Id = 1, Name = "Carteira",    InitialBalance =  200.00m },
        new AccountModel { Id = 2, Name = "Banco Inter", InitialBalance = 1200.00m }
    };

    private static int _nextId = 3;

    public List<AccountModel> GetAll()
    {
        return new List<AccountModel>(_accounts);
    }

    public AccountModel? GetById(int id)
    {
        foreach (var account in _accounts)
        {
            if (account.Id == id)
            {
                return account;
            }
        }

        return null;
    }

    public AccountModel Add(AccountModel account)
    {
        account.Id = _nextId;
        _nextId = _nextId + 1;

        _accounts.Add(account);
        return account;
    }

    public AccountModel? Update(int id, AccountModel account)
    {
        var existing = GetById(id);

        if (existing == null)
        {
            return null;
        }

        existing.Name = account.Name;
        existing.InitialBalance = account.InitialBalance;

        return existing;
    }

    public bool Delete(int id)
    {
        var account = GetById(id);

        if (account == null)
        {
            return false;
        }

        _accounts.Remove(account);
        return true;
    }
}
