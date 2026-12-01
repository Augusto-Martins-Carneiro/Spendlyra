namespace SpendlyraApi.Services;

// The answer to "how is this category doing this month?".
// It is a plain class with properties, same idea as a model, and it
// exists so the Controller does not have to do any arithmetic.
public class BudgetReport
{
    public string Category { get; set; } = string.Empty;

    public int Year { get; set; }

    public int Month { get; set; }

    // False when MonthlyBudget is zero, which means the category
    // has no limit defined.
    public bool HasBudget { get; set; }

    public decimal Budget { get; set; }

    public decimal Spent { get; set; }

    // Null when there is no budget: without a limit there is
    // nothing left over to report.
    public decimal? Remaining { get; set; }
}
