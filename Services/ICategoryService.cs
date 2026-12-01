using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Services;

// The contract with CategoriesController.
public interface ICategoryService
{
    List<CategoryModel> GetAll();
    CategoryModel? GetById(int id);
    CategoryModel? Create(CategoryModel category, out string error);
    CategoryModel? Update(int id, CategoryModel category, out string error);

    // False when the category cannot be deleted, with the reason
    // in "error". A category still used by transactions stays.
    bool Delete(int id, out string error);

    // How this category is doing in a given month.
    // Null when the category does not exist.
    BudgetReport? GetBudget(int categoryId, int year, int month);
}
