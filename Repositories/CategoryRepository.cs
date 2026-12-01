using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// Same shape as TransactionRepository: stores and finds, decides
// nothing. The comments on the decisions are over there.
public class CategoryRepository : ICategoryRepository
{
    private static List<CategoryModel> _categories = new List<CategoryModel>
    {
        new CategoryModel { Id = 1, Name = "Salário",    MonthlyBudget =   0.00m },
        new CategoryModel { Id = 2, Name = "Transporte", MonthlyBudget = 400.00m },
        new CategoryModel { Id = 3, Name = "Mercado",    MonthlyBudget = 800.00m }
    };

    private static int _nextId = 4;

    public List<CategoryModel> GetAll()
    {
        return new List<CategoryModel>(_categories);
    }

    public CategoryModel? GetById(int id)
    {
        foreach (var category in _categories)
        {
            if (category.Id == id)
            {
                return category;
            }
        }

        return null;
    }

    public CategoryModel Add(CategoryModel category)
    {
        category.Id = _nextId;
        _nextId = _nextId + 1;

        _categories.Add(category);
        return category;
    }

    public CategoryModel? Update(int id, CategoryModel category)
    {
        var existing = GetById(id);

        if (existing == null)
        {
            return null;
        }

        existing.Name = category.Name;
        existing.MonthlyBudget = category.MonthlyBudget;

        return existing;
    }

    public bool Delete(int id)
    {
        var category = GetById(id);

        if (category == null)
        {
            return false;
        }

        _categories.Remove(category);
        return true;
    }
}
