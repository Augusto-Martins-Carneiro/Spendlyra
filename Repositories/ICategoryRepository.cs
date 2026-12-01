using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// Same contract as ITransactionRepository, for categories.
public interface ICategoryRepository
{
    List<CategoryModel> GetAll();
    CategoryModel? GetById(int id);
    CategoryModel Add(CategoryModel category);
    CategoryModel? Update(int id, CategoryModel category);
    bool Delete(int id);
}
