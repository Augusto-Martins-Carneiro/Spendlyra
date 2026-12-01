namespace SpendlyraApi.Repositories.Models;

// The core model: one transaction, money in or out.
public class TransactionModel
{
    public int Id { get; set; }

    public string Description { get; set; } = string.Empty;

    // decimal, not double: double loses cents on rounding.
    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public DateTime Date { get; set; }

    // Linked by id, the way a foreign key works.
    public int CategoryId { get; set; }

    public int AccountId { get; set; }
}

// Example:
//Id           = 1
//Description  = "Mercado do mês"
//Amount       = 250.00
//Type         = Expense
//Date         = 10/09/2026
//CategoryId   = 3   -> Mercado
//AccountId    = 2   -> Banco Inter
