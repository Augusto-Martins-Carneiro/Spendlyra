using Microsoft.Data.Sqlite;

namespace SpendlyraApi.Repositories;

// The database is a single file, spendlyra.db, created next to the
// program on the first run. No server to install, no password.
public class Database
{
    private const string ConnectionString = "Data Source=spendlyra.db";

    // Every repository method opens a connection, uses it, and closes
    // it. The "using" block is what guarantees the closing.
    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    // Called once, from Program.cs, before the API starts answering.
    public static void Create()
    {
        using (var connection = Open())
        {
            var command = connection.CreateCommand();

            // IF NOT EXISTS: running twice does not destroy anything.
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Accounts (
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name           TEXT    NOT NULL,
                    InitialBalance TEXT    NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Categories (
                    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name          TEXT    NOT NULL,
                    MonthlyBudget TEXT    NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Transactions (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Description TEXT    NOT NULL,
                    Amount      TEXT    NOT NULL,
                    Type        INTEGER NOT NULL,
                    Date        TEXT    NOT NULL,
                    CategoryId  INTEGER NOT NULL,
                    AccountId   INTEGER NOT NULL
                );";

            command.ExecuteNonQuery();
        }

        Seed();
    }

    // Um dia do mês corrente, contado a partir do dia 1. Nunca
    // devolve data futura: se o mês mal começou, devolve hoje.
    private static string DiaDoMes(int somar)
    {
        var primeiro = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var data = primeiro.AddDays(somar);

        if (data > DateTime.Today)
        {
            data = DateTime.Today;
        }

        return data.ToString("yyyy-MM-dd");
    }

    // Puts the example rows in, but only on an empty database, so a
    // restart never duplicates them.
    private static void Seed()
    {
        using (var connection = Open())
        {
            var count = connection.CreateCommand();
            count.CommandText = "SELECT COUNT(*) FROM Accounts";

            if (Convert.ToInt32(count.ExecuteScalar()) > 0)
            {
                return;
            }

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Accounts (Name, InitialBalance) VALUES
                    ('Carteira', '200.00'),
                    ('Banco Inter', '1200.00');

                INSERT INTO Categories (Name, MonthlyBudget) VALUES
                    ('Salário', '0.00'),
                    ('Transporte', '400.00'),
                    ('Mercado', '800.00');

                INSERT INTO Transactions (Description, Amount, Type, Date, CategoryId, AccountId) VALUES
                    ('Salário do mês', '3200.00', 1, @dia1, 1, 2),
                    ('Mercado do mês',  '250.00', 2, @dia2, 3, 2),
                    ('Combustível',     '180.00', 2, @dia3, 2, 2);";

            // As datas são sempre do mês corrente, para que a tela de
            // orçamento tenha o que mostrar em qualquer mês que a
            // aplicação for aberta.
            command.Parameters.AddWithValue("@dia1", DiaDoMes(0));
            command.Parameters.AddWithValue("@dia2", DiaDoMes(4));
            command.Parameters.AddWithValue("@dia3", DiaDoMes(6));

            command.ExecuteNonQuery();
        }
    }
}
