using Microsoft.Data.SqlClient;
using System.Globalization;

namespace PracticeDbApp;

internal static class Program
{
    private static string GetConnectionString()
    {
        var cs = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
        if (string.IsNullOrWhiteSpace(cs))
        {
            throw new InvalidOperationException(
                "Переменная окружения PRACTICE_DB_CONNECTION не задана. " +
                "Пример: Server=localhost;Database=PracticeDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        return cs;
    }

    // ========== Task 28: подключение и SELECT ==========
    private static async Task Task28_SelectEmployeesAsync()
    {
        Console.WriteLine("=== Task 28: SELECT сотрудников ===");
        var connectionString = GetConnectionString();

        await using var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync();
            Console.WriteLine("Соединение открыто.\n");

            const string sql = "SELECT EmployeeName, Salary FROM Employees ORDER BY EmployeeName";
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            Console.WriteLine($"{"Имя",-25} {"Зарплата",12}");
            Console.WriteLine(new string('-', 40));

            while (await reader.ReadAsync())
            {
                var name = reader.GetString(0);
                var salary = reader.GetDecimal(1);
                Console.WriteLine($"{name,-25} {salary,12:N2}");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"SqlException: {ex.Message}");
            throw;
        }
    }

    // ========== Task 29: параметризованный INSERT ==========
    private static async Task AddEmployeeAsync(string name, decimal salary, int departmentId)
    {
        var connectionString = GetConnectionString();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId, ManagerId)
            VALUES (@name, @salary, @hireDate, @deptId, NULL);";

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@salary", salary);
        command.Parameters.AddWithValue("@hireDate", DateTime.Today);
        command.Parameters.AddWithValue("@deptId", departmentId);

        try
        {
            var rows = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Вставлено строк: {rows}");
        }
        catch (SqlException ex) when (ex.Number == 547) // FK violation
        {
            Console.WriteLine($"Ошибка FK: отдел {departmentId} не существует. {ex.Message}");
            throw;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"SqlException: {ex.Message}");
            throw;
        }
    }

    private static async Task Task29_InsertEmployeeAsync()
    {
        Console.WriteLine("\n=== Task 29: параметризованный INSERT ===");

        await AddEmployeeAsync("Тестовый Сотрудник", 55000m, 1);

        // Подтверждение
        var connectionString = GetConnectionString();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string checkSql = @"
            SELECT EmployeeId, EmployeeName, Salary, DepartmentId
            FROM Employees
            WHERE EmployeeName = @name";

        await using var cmd = new SqlCommand(checkSql, connection);
        cmd.Parameters.AddWithValue("@name", "Тестовый Сотрудник");

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            Console.WriteLine($"Подтверждение: Id={reader.GetInt32(0)}, " +
                              $"Name={reader.GetString(1)}, " +
                              $"Salary={reader.GetDecimal(2)}, " +
                              $"Dept={reader.GetInt32(3)}");
        }
        else
        {
            Console.WriteLine("Сотрудник не найден после вставки.");
        }
    }

    // ========== Task 30: мини-отчёт по отделам ==========
    private static async Task Task30_DepartmentReportAsync()
    {
        Console.WriteLine("\n=== Task 30: отчёт по отделам ===");
        var connectionString = GetConnectionString();

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT
                d.DepartmentName,
                COUNT(e.EmployeeId) AS EmpCount,
                AVG(e.Salary) AS AvgSalary
            FROM Departments d
            LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
            GROUP BY d.DepartmentName
            ORDER BY d.DepartmentName";

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        Console.WriteLine($"{"Отдел",-20} {"Сотрудников",12} {"Средняя зарплата",18}");
        Console.WriteLine(new string('-', 52));

        var hasRows = false;
        while (await reader.ReadAsync())
        {
            hasRows = true;
            var deptName = reader.GetString(0);
            var empCount = reader.GetInt32(1);
            var avgSalary = reader.IsDBNull(2)
                ? "N/A"
                : reader.GetDecimal(2).ToString("N2", CultureInfo.InvariantCulture);

            Console.WriteLine($"{deptName,-20} {empCount,12} {avgSalary,18}");
        }

        if (!hasRows)
        {
            Console.WriteLine("Нет данных.");
        }
    }

    private static async Task Main(string[] args)
    {
        try
        {
            // Раскомментируйте нужные задания
            await Task28_SelectEmployeesAsync();
            // await Task29_InsertEmployeeAsync();
            await Task30_DepartmentReportAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
