using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// The contract with the data layer: says WHAT it must do,
// never HOW. Today it is a list in memory, tomorrow it can
// be a database, and nothing above needs to change.
public interface ITransactionRepository
{
    List<TransactionModel> GetAll();
    List<TransactionModel> GetByAccount(int accountId);
    TransactionModel? GetById(int id);
    TransactionModel Add(TransactionModel transaction);
    TransactionModel? Update(int id, TransactionModel transaction);
    bool Delete(int id);
}
