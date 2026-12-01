using Microsoft.Data.Sqlite;
using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// Same contract as CategoryRepository, talking to SQLite.
public class CategorySqliteRepository : ICategoryRepository
{
    public List<CategoryModel> GetAll()
    {
        List<CategoryModel> list = new List<CategoryModel>();

        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, MonthlyBudget FROM Categories ORDER BY Id";

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(Read(reader));
                }
            }
        }

        return list;
    }

    public CategoryModel? GetById(int id)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, MonthlyBudget FROM Categories WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    return Read(reader);
                }
            }
        }

        return null;
    }

    public CategoryModel Add(CategoryModel category)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Categories (Name, MonthlyBudget)
                VALUES (@name, @monthlyBudget);
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("@name", category.Name);
            command.Parameters.AddWithValue("@monthlyBudget", category.MonthlyBudget);

            category.Id = Convert.ToInt32(command.ExecuteScalar());
        }

        return category;
    }

    public CategoryModel? Update(int id, CategoryModel category)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Categories SET
                    Name          = @name,
                    MonthlyBudget = @monthlyBudget
                WHERE Id = @id";

            command.Parameters.AddWithValue("@name", category.Name);
            command.Parameters.AddWithValue("@monthlyBudget", category.MonthlyBudget);
            command.Parameters.AddWithValue("@id", id);

            if (command.ExecuteNonQuery() == 0)
            {
                return null;
            }
        }

        return GetById(id);
    }

    public bool Delete(int id)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Categories WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }

    private CategoryModel Read(SqliteDataReader reader)
    {
        var category = new CategoryModel();

        category.Id = reader.GetInt32(0);
        category.Name = reader.GetString(1);
        category.MonthlyBudget = reader.GetDecimal(2);

        return category;
    }
}
