using Microsoft.Data.Sqlite;
using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// The same contract as TransactionRepository, but talking to SQLite
// instead of a list in memory. Nothing above this file changed when
// it was added: that is what the interface is for.
//
// Every value goes in as a PARAMETER (@id, @description...), never
// glued into the SQL text. Gluing is what opens SQL injection.
public class TransactionSqliteRepository : ITransactionRepository
{
    private const string Columns =
        "Id, Description, Amount, Type, Date, CategoryId, AccountId";

    public List<TransactionModel> GetAll()
    {
        List<TransactionModel> list = new List<TransactionModel>();

        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = "SELECT " + Columns + " FROM Transactions ORDER BY Id";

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

    public List<TransactionModel> GetByAccount(int accountId)
    {
        List<TransactionModel> list = new List<TransactionModel>();

        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText =
                "SELECT " + Columns + " FROM Transactions WHERE AccountId = @accountId ORDER BY Id";
            command.Parameters.AddWithValue("@accountId", accountId);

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

    public TransactionModel? GetById(int id)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText =
                "SELECT " + Columns + " FROM Transactions WHERE Id = @id";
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

    public TransactionModel Add(TransactionModel transaction)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();

            // last_insert_rowid() gives back the Id the database just
            // generated. This is the difference from the in-memory
            // version, where the repository had to count by itself.
            command.CommandText = @"
                INSERT INTO Transactions (Description, Amount, Type, Date, CategoryId, AccountId)
                VALUES (@description, @amount, @type, @date, @categoryId, @accountId);
                SELECT last_insert_rowid();";

            AddParameters(command, transaction);

            transaction.Id = Convert.ToInt32(command.ExecuteScalar());
        }

        return transaction;
    }

    public TransactionModel? Update(int id, TransactionModel transaction)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();

            // The Id is not in the SET list: it identifies the row.
            command.CommandText = @"
                UPDATE Transactions SET
                    Description = @description,
                    Amount      = @amount,
                    Type        = @type,
                    Date        = @date,
                    CategoryId  = @categoryId,
                    AccountId   = @accountId
                WHERE Id = @id";

            AddParameters(command, transaction);
            command.Parameters.AddWithValue("@id", id);

            // Zero rows changed means the id does not exist.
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
            command.CommandText = "DELETE FROM Transactions WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }

    // Turns one row of the result into a model.
    private TransactionModel Read(SqliteDataReader reader)
    {
        var transaction = new TransactionModel();

        transaction.Id = reader.GetInt32(0);
        transaction.Description = reader.GetString(1);
        transaction.Amount = reader.GetDecimal(2);
        // The database stores the number, so it comes back as an int
        // and is cast to the enum.
        transaction.Type = (TransactionType)reader.GetInt32(3);
        transaction.Date = reader.GetDateTime(4);
        transaction.CategoryId = reader.GetInt32(5);
        transaction.AccountId = reader.GetInt32(6);

        return transaction;
    }

    private void AddParameters(SqliteCommand command, TransactionModel transaction)
    {
        command.Parameters.AddWithValue("@description", transaction.Description);
        command.Parameters.AddWithValue("@amount", transaction.Amount);
        command.Parameters.AddWithValue("@type", (int)transaction.Type);
        command.Parameters.AddWithValue("@date", transaction.Date.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@categoryId", transaction.CategoryId);
        command.Parameters.AddWithValue("@accountId", transaction.AccountId);
    }
}
