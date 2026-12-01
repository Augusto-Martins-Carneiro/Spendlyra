namespace SpendlyraApi.Repositories.Models;

// What the money was for: Groceries, Transport, Salary.
// A model of its own, not a text field, so renaming it
// fixes every past transaction at once.
public class CategoryModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Monthly limit. Zero means no budget defined.
    public decimal MonthlyBudget { get; set; }
}

// Example:
//Id            = 3
//Name          = "Mercado"
//MonthlyBudget = 800.00
//
// The transaction above used 250.00 of these 800.00.
