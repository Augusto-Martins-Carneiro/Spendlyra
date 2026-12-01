using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Services;

// The contract with AccountsController.
public interface IAccountService
{
    List<AccountModel> GetAll();
    AccountModel? GetById(int id);
    AccountModel? Create(AccountModel account, out string error);
    AccountModel? Update(int id, AccountModel account, out string error);

    // False when the account cannot be deleted, with the reason in
    // "error". An account still used by transactions stays.
    bool Delete(int id, out string error);

    // Null when the account does not exist.
    decimal? GetBalance(int accountId);
}
