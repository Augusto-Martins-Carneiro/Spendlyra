using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Services;

// The contract with the Controller. The Controller depends on
// this interface, never on the concrete class.
public interface ITransactionService
{
    List<TransactionModel> GetAll();
    TransactionModel? GetById(int id);

    // Both return null when a business rule is broken, and the
    // reason comes back in "error".
    TransactionModel? Create(TransactionModel transaction, out string error);
    TransactionModel? Update(int id, TransactionModel transaction, out string error);

    bool Delete(int id);
}
