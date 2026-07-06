using Microsoft.Data.Sqlite;
using ExpenseTracker.Models;

namespace ExpenseTracker;

public class Database
{
    private string dbPath = Path.Combine(AppContext.BaseDirectory, "expenses.db");

    /// <summary>
    /// Creates database Transactions
    /// </summary>
    public void Init()
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER  PRIMARY KEY AUTOINCREMENT,
                Amount REAL NOT NULL,
                Description TEXT NOT NULL,
                Category TEXT NOT NULL,
                Type TEXT NOT NULL,
                Date TEXT NOT NULL
            )";
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Reads all transactions from database
    /// </summary>
    /// <returns></returns>
    public List<Transaction> GetAll()
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = "Select Id, Amount, Description, Category, Type, Date FROM Transactions";
        
        var transactions = new List<Transaction>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            transactions.Add(new Transaction
            {
                Id = reader.GetInt32(0),
                Amount = reader.GetDecimal(1),
                Description = reader.GetString(2),
                Category = reader.GetString(3),
                Type = reader.GetString(4),
                Date = reader.GetString(5) 
            });
        }
        return transactions;
    }

    /// <summary>
    /// Adds a transaction to the database and sets its ID
    /// </summary>
    public void Add(Transaction t)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Transactions (Amount, Description, Category, Type, Date)
            VALUES ($amount, $description, $category, $type, $date);
            SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$amount", t.Amount);
        command.Parameters.AddWithValue("$description", t.Description);
        command.Parameters.AddWithValue("$category", t.Category);
        command.Parameters.AddWithValue("$type", t.Type);
        command.Parameters.AddWithValue("$date", t.Date);

        t.Id = Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>
    /// Deletes a transaction by its Id
    /// </summary>
    /// <param name="id"></param>
    public void Delete(int id)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Transactions WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Updates existing transaction by its ID
    /// </summary>
    /// <param name="id"></param>
    /// <param name="t"></param>
    public void Update(int id, Transaction t)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Transactions
            SET Amount = $amount, Description = $description, Category = $category, Type = $type, Date = $date
            WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$amount", t.Amount);
        command.Parameters.AddWithValue("$description", t.Description);
        command.Parameters.AddWithValue("$category", t.Category);
        command.Parameters.AddWithValue("$type", t.Type);
        command.Parameters.AddWithValue("$date", t.Date);
        command.ExecuteNonQuery();
        
    }

    /// <summary>
    /// Returns total Income, total Expenses and Balance
    /// </summary>
    public object GetSummary()
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT
                COALESCE(SUM(CASE WHEN TYPE = 'income' THEN Amount ELSE 0 END), 0) AS TotalIncome,
                COALESCE(SUM(CASE WHEN TYPE = 'expense' THEN Amount ELSE 0 END), 0) AS TotalExpenses
            FROM Transactions";

        using var reader = command.ExecuteReader();
        reader.Read();

        var income = reader.GetDecimal(0);
        var expenses = reader.GetDecimal(1);

        return new
        {
            TotalIncome = income,
            TotalExpenses = expenses,
            Balance = income - expenses
        };
    }

    public object GetByCategory()
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Category, Type, SUM(Amount) AS Total
            FROM Transactions
            GROUP BY Category, Type
            ORDER BY Total DESC";

        var results = new List<object>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new
            {
                Category = reader.GetString(0),
                Type = reader.GetString(1),
                Total = reader.GetDecimal(2)
            });
        }
        return results;
    }
    
}

