using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// Same contract as ITransactionRepository, for accounts.
public interface IAccountRepository
{
    List<AccountModel> GetAll();
    AccountModel? GetById(int id);
    AccountModel Add(AccountModel account);
    AccountModel? Update(int id, AccountModel account);
    bool Delete(int id);
}
