namespace SpendlyraApi.Repositories.Models;

public enum TransactionType
{
    Income = 1,
    Expense = 2
}

// Example:
//Income  = 1  -> "Salário de setembro", money comes in
//Expense = 2  -> "Mercado do mês", money goes out
//
// The database stores the number, not the name.
