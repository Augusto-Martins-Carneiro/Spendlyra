using Microsoft.Data.Sqlite;
using SpendlyraApi.Repositories.Models;

namespace SpendlyraApi.Repositories;

// Same contract as AccountRepository, talking to SQLite.
public class AccountSqliteRepository : IAccountRepository
{
    public List<AccountModel> GetAll()
    {
        List<AccountModel> list = new List<AccountModel>();

        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, InitialBalance FROM Accounts ORDER BY Id";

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

    public AccountModel? GetById(int id)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, InitialBalance FROM Accounts WHERE Id = @id";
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

    public AccountModel Add(AccountModel account)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Accounts (Name, InitialBalance)
                VALUES (@name, @initialBalance);
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("@name", account.Name);
            command.Parameters.AddWithValue("@initialBalance", account.InitialBalance);

            account.Id = Convert.ToInt32(command.ExecuteScalar());
        }

        return account;
    }

    public AccountModel? Update(int id, AccountModel account)
    {
        using (var connection = Database.Open())
        {
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Accounts SET
                    Name           = @name,
                    InitialBalance = @initialBalance
                WHERE Id = @id";

            command.Parameters.AddWithValue("@name", account.Name);
            command.Parameters.AddWithValue("@initialBalance", account.InitialBalance);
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
            command.CommandText = "DELETE FROM Accounts WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }

    private AccountModel Read(SqliteDataReader reader)
    {
        var account = new AccountModel();

        account.Id = reader.GetInt32(0);
        account.Name = reader.GetString(1);
        account.InitialBalance = reader.GetDecimal(2);

        return account;
    }
}
