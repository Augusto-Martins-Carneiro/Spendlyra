namespace SpendlyraApi.Repositories.Models;

// Where the money is: wallet, bank, savings.
public class AccountModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Initial, not current: the current balance is calculated
    // (initial + income - expenses) in the Service layer.
    // Storing it would create a second source of truth.
    public decimal InitialBalance { get; set; }
}

// Example:
//Id             = 2
//Name           = "Banco Inter"
//InitialBalance = 1200.00
//
// After the transaction above: 1200.00 - 250.00 = 950.00
// The 950 is calculated, never stored here.
