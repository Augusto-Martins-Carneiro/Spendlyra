using SpendlyraApi.Repositories;
using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly ITransactionRepository _transactions;

    public CategoryService(ICategoryRepository categories, ITransactionRepository transactions)
    {
        _categories = categories;
        _transactions = transactions;
    }

    public List<CategoryModel> GetAll()
    {
        return _categories.GetAll();
    }

    public CategoryModel? GetById(int id)
    {
        return _categories.GetById(id);
    }

    public CategoryModel? Create(CategoryModel category, out string error)
    {
        if (IsValid(category, out error) == false)
        {
            return null;
        }

        return _categories.Add(category);
    }

    public CategoryModel? Update(int id, CategoryModel category, out string error)
    {
        if (IsValid(category, out error) == false)
        {
            return null;
        }

        var updated = _categories.Update(id, category);

        if (updated == null)
        {
            error = "Category not found.";
        }

        return updated;
    }

    // Deleting a category that transactions still point to would
    // leave those transactions broken: they would keep a CategoryId
    // that no longer exists, and could not even be edited again.
    public bool Delete(int id, out string error)
    {
        foreach (var transaction in _transactions.GetAll())
        {
            if (transaction.CategoryId == id)
            {
                error = "This category is used by transactions and cannot be deleted.";
                return false;
            }
        }

        error = "";
        return _categories.Delete(id);
    }

    // All the arithmetic lives here, not in the Controller.
    public BudgetReport? GetBudget(int categoryId, int year, int month)
    {
        var category = _categories.GetById(categoryId);

        if (category == null)
        {
            return null;
        }

        var report = new BudgetReport();
        report.Category = category.Name;
        report.Year = year;
        report.Month = month;
        report.Budget = category.MonthlyBudget;
        report.Spent = GetSpent(categoryId, year, month);
        report.HasBudget = category.MonthlyBudget > 0;

        // Zero means "no budget defined", so there is no limit to
        // subtract from and Remaining stays null.
        if (report.HasBudget)
        {
            report.Remaining = report.Budget - report.Spent;
        }

        return report;
    }

    // Private: on its own it cannot tell "no expenses" from
    // "category does not exist" - both would be zero. GetBudget is
    // the one that answers, and it checks the category first.
    private decimal GetSpent(int categoryId, int year, int month)
    {
        decimal total = 0;

        foreach (var transaction in _transactions.GetAll())
        {
            // Only expenses count against a budget, and only the
            // ones from the month being asked about.
            if (transaction.CategoryId == categoryId
                && transaction.Type == TransactionType.Expense
                && transaction.Date.Year == year
                && transaction.Date.Month == month)
            {
                total = total + transaction.Amount;
            }
        }

        return total;
    }

    private bool IsValid(CategoryModel category, out string error)
    {
        if (category.Name == null || category.Name.Trim() == "")
        {
            error = "Category name is required.";
            return false;
        }

        // Zero is valid and means "no budget defined".
        if (category.MonthlyBudget < 0)
        {
            error = "Monthly budget cannot be negative.";
            return false;
        }

        error = "";
        return true;
    }
}
