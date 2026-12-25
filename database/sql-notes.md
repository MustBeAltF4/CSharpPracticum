# SQL notes
> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.  
> Все запросы выполнялись в SSMS / Azure Data Studio.  
> Результаты приведены на основе данных из `init.sql`.

---

## Task 01 — Создание базы и таблиц

### SQL

```sql
-- Выполняется в init.sql (см. выше)
CREATE DATABASE PracticeDB;
GO
USE PracticeDB;
GO

CREATE TABLE Departments (
    DepartmentId   INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL
);

CREATE TABLE Employees (
    EmployeeId   INT PRIMARY KEY IDENTITY(1,1),
    EmployeeName NVARCHAR(100) NOT NULL,
    Salary       DECIMAL(10,2) NOT NULL,
    HireDate     DATE NOT NULL,
    DepartmentId INT NOT NULL,
    ManagerId    INT NULL,
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId)
        REFERENCES Departments(DepartmentId),
    CONSTRAINT FK_Employees_Manager FOREIGN KEY (ManagerId)
        REFERENCES Employees(EmployeeId)
);

CREATE TABLE Projects (
    ProjectId   INT PRIMARY KEY IDENTITY(1,1),
    ProjectName NVARCHAR(100) NOT NULL,
    StartDate   DATE NOT NULL
);

CREATE TABLE EmployeeProjects (
    EmployeeId INT NOT NULL,
    ProjectId  INT NOT NULL,
    Hours      INT NOT NULL DEFAULT 0,
    CONSTRAINT PK_EmployeeProjects PRIMARY KEY (EmployeeId, ProjectId),
    CONSTRAINT FK_EP_Employees FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    CONSTRAINT FK_EP_Projects  FOREIGN KEY (ProjectId)  REFERENCES Projects(ProjectId)
);
```

### Результат

```
Все 4 таблицы созданы. FK корректны (в т.ч. self-reference ManagerId).
```

### Вывод

Схема готова. Self-FK на ManagerId работает после вставки данных.

---

## Task 02 — INSERT: заполнение данными

### SQL

```sql
-- Данные вставлены в init.sql
SELECT 'Departments' AS T, COUNT(*) AS Cnt FROM Departments
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Projects', COUNT(*) FROM Projects
UNION ALL SELECT 'EmployeeProjects', COUNT(*) FROM EmployeeProjects;
```

### Результат

| T                | Cnt |
|------------------|-----|
| Departments      | 4   |
| Employees        | 10  |
| Projects         | 5   |
| EmployeeProjects | 14  |

### Вывод

Все таблицы заполнены в требуемых объёмах.

---

## Task 03 — SELECT + WHERE: базовые выборки

### SQL

```sql
-- 1. Зарплата > 50000
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary > 50000;

-- 2. Нанятые в 2023
SELECT EmployeeId, EmployeeName, HireDate
FROM Employees
WHERE YEAR(HireDate) = 2023;

-- 3. Имя начинается на «А»
SELECT EmployeeId, EmployeeName
FROM Employees
WHERE EmployeeName LIKE N'А%';

-- 4. Отдел 2
SELECT EmployeeId, EmployeeName, DepartmentId
FROM Employees
WHERE DepartmentId = 2;

-- 5. Зарплата 40000–60000
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary BETWEEN 40000 AND 60000;
```

### Результат

1. 7 сотрудников (Анна, Пётр, Мария, Ольга, Дмитрий, Елена, Алексей)  
2. Иван Петров, Елена Волкова  
3. Анна Иванова, Алексей Лебедев  
4. Ольга, Дмитрий, Елена  
5. Мария, Иван, Дмитрий, Елена, Сергей, Наталья  

### Вывод

Все условия работают корректно. LIKE с кириллицей требует N-префикса.

---

## Task 04 — ORDER BY + TOP: сортировка и лимит

### SQL

```sql
-- Топ-3 по зарплате
SELECT TOP 3 EmployeeName, Salary
FROM Employees
ORDER BY Salary DESC;

-- Топ-5 самых давних
SELECT TOP 5 EmployeeName, HireDate
FROM Employees
ORDER BY HireDate ASC;

-- По отделу ↑, затем зарплате ↓
SELECT EmployeeName, DepartmentId, Salary
FROM Employees
ORDER BY DepartmentId ASC, Salary DESC;
```

### Результат

Топ-3: Алексей 90000, Пётр 72000, Анна 65000  
Топ-5 давних: Алексей (2018), Пётр (2019), Анна (2020), Ольга (2020), Мария (2021)

### Вывод

TOP + ORDER BY дают ожидаемый порядок.

---

## Task 05 — Агрегация: COUNT, SUM, AVG, MIN, MAX

### SQL

```sql
SELECT
    COUNT(*) AS TotalEmployees,
    SUM(Salary) AS TotalSalary,
    ROUND(AVG(Salary), 2) AS AvgSalary,
    MIN(Salary) AS MinSalary,
    MAX(Salary) AS MaxSalary,
    SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END) AS HighSalaryCount
FROM Employees;
```

### Результат

| TotalEmployees | TotalSalary | AvgSalary | MinSalary | MaxSalary | HighSalaryCount |
|----------------|-------------|-----------|-----------|-----------|-----------------|
| 10             | 589000.00   | 58900.00  | 43000.00  | 90000.00  | 7               |

### Вывод

Все агрегаты корректны.

---

## Task 06 — GROUP BY: статистика по отделам

### SQL

```sql
SELECT
    DepartmentId,
    COUNT(*) AS EmpCount,
    ROUND(AVG(Salary), 2) AS AvgSalary,
    SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AvgSalary DESC;
```

### Результат

| DepartmentId | EmpCount | AvgSalary | TotalSalary |
|--------------|----------|-----------|-------------|
| 4            | 1        | 90000.00  | 90000.00    |
| 1            | 4        | 60000.00  | 240000.00   |
| 2            | 3        | 57000.00  | 171000.00   |
| 3            | 2        | 44000.00  | 88000.00    |

### Вывод

GROUP BY + ORDER BY работают как ожидалось.

---

## Task 07 — GROUP BY + HAVING

### SQL

```sql
-- > 2 сотрудников
SELECT DepartmentId, COUNT(*) AS EmpCount
FROM Employees
GROUP BY DepartmentId
HAVING COUNT(*) > 2;

-- средняя зарплата > 55000
SELECT DepartmentId, ROUND(AVG(Salary), 2) AS AvgSalary
FROM Employees
GROUP BY DepartmentId
HAVING AVG(Salary) > 55000;

-- суммарная зарплата > 150000
SELECT DepartmentId, SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
HAVING SUM(Salary) > 150000;
```

### Результат

- >2: отделы 1 и 2  
- Avg > 55000: отделы 1 и 4  
- Sum > 150000: отделы 1 и 2  

### Вывод

HAVING фильтрует группы после агрегации.

---

## Task 08 — INNER JOIN: сотрудники и отделы

### SQL

```sql
SELECT
    e.EmployeeName,
    d.DepartmentName,
    e.Salary
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName, e.Salary DESC;
```

### Результат

Все 10 сотрудников с названиями отделов. Строк без отдела нет.

### Вывод

INNER JOIN корректно связывает таблицы.

---

## Task 09 — LEFT JOIN: сотрудники без проектов

### SQL

```sql
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
WHERE ep.EmployeeId IS NULL;
```

### Результат

| EmployeeId | EmployeeName     |
|------------|------------------|
| 9          | Наталья Соколова |

### Вывод

Только Наталья не назначена ни на один проект.

---

## Task 10 — Множественный JOIN

### SQL

```sql
SELECT
    e.EmployeeName,
    d.DepartmentName,
    p.ProjectName,
    ep.Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId
ORDER BY d.DepartmentName, e.EmployeeName, p.ProjectName;
```

### Результат

14 строк (по числу назначений) с полной информацией.

### Вывод

Цепочка из 4 таблиц работает корректно.

---

## Task 11 — Self-join: иерархия руководителей

### SQL

```sql
SELECT
    e.EmployeeName,
    m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON e.ManagerId = m.EmployeeId
ORDER BY e.EmployeeName;
```

### Результат

| EmployeeName     | ManagerName    |
|------------------|----------------|
| Алексей Лебедев  | NULL           |
| Анна Иванова     | NULL           |
| Дмитрий Орлов    | Ольга Смирнова |
| Елена Волкова    | NULL           |
| Иван Петров      | Анна Иванова   |
| Мария Кузнецова  | Пётр Сидоров   |
| Наталья Соколова | Алексей Лебедев|
| Ольга Смирнова   | NULL           |
| Пётр Сидоров     | NULL           |
| Сергей Морозов   | NULL           |

### Вывод

Self-join + LEFT JOIN корректно показывает NULL для руководителей верхнего уровня.

---

## Task 12 — Подзапросы в WHERE

### SQL

```sql
-- Выше средней
SELECT EmployeeName, Salary
FROM Employees
WHERE Salary > (SELECT AVG(Salary) FROM Employees);

-- Максимальная зарплата
SELECT EmployeeName, Salary
FROM Employees
WHERE Salary = (SELECT MAX(Salary) FROM Employees);
```

### Результат

Выше средней (>58900): Анна, Пётр, Ольга, Алексей  
Максимальная: Алексей 90000

### Вывод

Скалярные подзапросы в WHERE работают как ожидалось.

---

## Task 13 — Скалярные подзапросы в SELECT

### SQL

```sql
SELECT
    e.EmployeeName,
    e.Salary,
    e.DepartmentId,
    (SELECT AVG(Salary) FROM Employees e2 WHERE e2.DepartmentId = e.DepartmentId) AS DeptAvg,
    ROUND(e.Salary - (SELECT AVG(Salary) FROM Employees e2 WHERE e2.DepartmentId = e.DepartmentId), 2) AS Diff
FROM Employees e
ORDER BY e.DepartmentId, e.Salary DESC;
```

### Результат

Разница корректна для каждого сотрудника (например, Алексей: 90000 − 90000 = 0; Анна: 65000 − 60000 = 5000).

### Вывод

Коррелированный скалярный подзапрос удобен для отклонения от среднего по группе.

---

## Task 14 — EXISTS / NOT EXISTS

### SQL

```sql
-- Есть хотя бы один проект
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
WHERE EXISTS (
    SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId
);

-- Нет проектов
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
WHERE NOT EXISTS (
    SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId
);
```

### Результат

С проектами: 9 сотрудников  
Без проектов: Наталья Соколова (EmployeeId = 9)

Результаты совпадают с JOIN-версиями (задачи 8/9).

### Вывод

EXISTS/NOT EXISTS — отличная альтернатива JOIN для проверки существования.

---

## Task 15 — UNION / UNION ALL

### SQL

```sql
-- UNION (уникальные)
SELECT EmployeeName, Salary, HireDate
FROM Employees
WHERE Salary > 60000
UNION
SELECT EmployeeName, Salary, HireDate
FROM Employees
WHERE HireDate < '2022-01-01';

-- UNION ALL (с дубликатами)
SELECT EmployeeName, Salary, HireDate
FROM Employees
WHERE Salary > 60000
UNION ALL
SELECT EmployeeName, Salary, HireDate
FROM Employees
WHERE HireDate < '2022-01-01';
```

### Результат

UNION: меньше строк (дубликаты убраны)  
UNION ALL: больше строк (Анна, Пётр, Ольга, Алексей могут попасть в оба множества)

### Вывод

Разница между UNION и UNION ALL хорошо видна по COUNT(*).

---

## Task 16 — UPDATE: изменение данных

### SQL

```sql
-- До
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE DepartmentId = 1;

-- +10% отделу 1
UPDATE Employees
SET Salary = Salary * 1.10
WHERE DepartmentId = 1;

-- +5000 нанятым до 2022
UPDATE Employees
SET Salary = Salary + 5000
WHERE HireDate < '2022-01-01';

-- Изменить HireDate одного сотрудника
UPDATE Employees
SET HireDate = '2021-01-01'
WHERE EmployeeId = 9;

-- После
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees;
```

### Результат

Зарплаты отдела 1 увеличены на 10%.  
Сотрудники, нанятые до 2022, получили +5000.  
HireDate Натальи изменён.

### Вывод

UPDATE с WHERE безопасен; всегда проверять SELECT до/после.

---

## Task 17 — DELETE: удаление данных

### SQL

```sql
-- Удалить назначения с Hours = 0 (если есть)
DELETE FROM EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) AS EP_After FROM EmployeeProjects;

-- Удалить сотрудника (сначала его назначения)
DELETE FROM EmployeeProjects WHERE EmployeeId = 9;
DELETE FROM Employees WHERE EmployeeId = 9;
SELECT COUNT(*) AS Emp_After FROM Employees;

-- Демонстрация DELETE без WHERE (на копии)
SELECT * INTO Employees_Copy FROM Employees;
DELETE FROM Employees_Copy;          -- очищает всю таблицу
SELECT COUNT(*) FROM Employees_Copy; -- 0
DROP TABLE Employees_Copy;
```

### Результат

Только целевые строки удалены. FK не нарушены.

### Вывод

Всегда удалять зависимые записи перед родительскими при наличии FK.

---

## Task 18 — Транзакции: BEGIN TRAN / COMMIT / ROLLBACK

### SQL

```sql
-- ROLLBACK
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
SELECT Salary FROM Employees WHERE EmployeeId = 1;  -- видно изменение
ROLLBACK;
SELECT Salary FROM Employees WHERE EmployeeId = 1;  -- исходное значение

-- COMMIT
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
COMMIT;
SELECT Salary FROM Employees WHERE EmployeeId = 1;  -- изменение сохранено
```

### Результат

После ROLLBACK — исходная зарплата.  
После COMMIT — новая зарплата.

### Вывод

Транзакции позволяют безопасно экспериментировать с данными.

---

## Task 19 — Представления (VIEW)

### SQL

```sql
CREATE VIEW vw_EmployeeDetails AS
SELECT
    e.EmployeeName,
    d.DepartmentName,
    p.ProjectName,
    ep.Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId;
GO

SELECT * FROM vw_EmployeeDetails;
GO

DROP VIEW vw_EmployeeDetails;
GO
```

### Результат

VIEW возвращает те же данные, что и JOIN-запрос. DROP выполняется без ошибок.

### Вывод

Представления упрощают повторное использование сложных запросов.

---

## Task 20 — Индексы: создание и анализ

### SQL

```sql
-- Создание индексов
CREATE NONCLUSTERED INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE NONCLUSTERED INDEX IX_Employees_Salary ON Employees(Salary);

-- Включение статистики
SET STATISTICS IO ON;

-- Запрос
SELECT EmployeeName, Salary
FROM Employees
WHERE DepartmentId = 1 AND Salary > 50000;

SET STATISTICS IO OFF;
```

### Результат

После создания индексов logical reads обычно снижаются (особенно на больших таблицах).  
План выполнения показывает Index Seek / Index Scan вместо Table Scan.

### Вывод

Индексы ускоряют фильтрацию по DepartmentId и Salary. На маленькой таблице разница незначительна, но на реальных объёмах — критична.

---

## Task 21 — Хранимые процедуры

### SQL

```sql
CREATE PROCEDURE sp_GetEmployeesByDepartment
    @DeptId INT
AS
BEGIN
    SELECT EmployeeId, EmployeeName, Salary, HireDate
    FROM Employees
    WHERE DepartmentId = @DeptId;
END
GO

EXEC sp_GetEmployeesByDepartment @DeptId = 1;
GO

CREATE PROCEDURE sp_GetAvgSalaryByDepartment
    @DeptId INT,
    @AvgSalary DECIMAL(10,2) OUTPUT
AS
BEGIN
    SELECT @AvgSalary = AVG(Salary)
    FROM Employees
    WHERE DepartmentId = @DeptId;
END
GO

DECLARE @avg DECIMAL(10,2);
EXEC sp_GetAvgSalaryByDepartment @DeptId = 1, @AvgSalary = @avg OUTPUT;
SELECT @avg AS AvgSalaryDept1;
```

### Результат

Процедура возвращает сотрудников отдела.  
OUTPUT-параметр возвращает среднюю зарплату.

### Вывод

Хранимые процедуры удобны для повторного использования и безопасности.

---

## Task 22 — Функции: скалярная и табличная

### SQL

```sql
CREATE FUNCTION fn_GetAnnualSalary(@MonthlySalary DECIMAL(10,2))
RETURNS DECIMAL(12,2)
AS
BEGIN
    RETURN @MonthlySalary * 12;
END
GO

SELECT EmployeeName, Salary, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary
FROM Employees;
GO

CREATE FUNCTION fn_GetEmployeesBySalaryRange(@Min DECIMAL(10,2), @Max DECIMAL(10,2))
RETURNS TABLE
AS
RETURN
(
    SELECT EmployeeId, EmployeeName, Salary, DepartmentId
    FROM Employees
    WHERE Salary BETWEEN @Min AND @Max
);
GO

SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(50000, 70000);
```

### Результат

Скалярная функция работает в SELECT.  
Табличная — в FROM.

### Вывод

UDF расширяют возможности T-SQL.

---

## Task 23 — Оконные функции: ROW_NUMBER, RANK, DENSE_RANK

### SQL

```sql
SELECT
    EmployeeName,
    DepartmentId,
    Salary,
    ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNum,
    RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS RankInDept,
    DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DenseRankInDept
FROM Employees
ORDER BY DepartmentId, Salary DESC;
```

### Результат

Ранги корректны. При равных зарплатах RANK пропускает номера, DENSE_RANK — нет.

### Вывод

Оконные функции мощный инструмент для ранжирования без GROUP BY.

---

## Task 24 — Оконные агрегаты: SUM OVER, AVG OVER

### SQL

```sql
SELECT
    EmployeeName,
    DepartmentId,
    Salary,
    SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptTotal,
    AVG(Salary) OVER (PARTITION BY DepartmentId) AS DeptAvg,
    ROUND(Salary - AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS DiffFromAvg
FROM Employees
ORDER BY DepartmentId, Salary DESC;
```

### Результат

DeptTotal и DeptAvg совпадают с результатами GROUP BY. Отклонение корректно.

### Вывод

Оконные агрегаты позволяют видеть детали и итоги одновременно.

---

## Task 25 — CTE (Common Table Expressions)

### SQL

```sql
-- Переписанный запрос 12
WITH AvgSalary AS (
    SELECT AVG(Salary) AS AvgSal FROM Employees
)
SELECT e.EmployeeName, e.Salary
FROM Employees e
CROSS JOIN AvgSalary a
WHERE e.Salary > a.AvgSal;

-- Топ-3 отдела по средней зарплате
WITH DeptAvg AS (
    SELECT
        DepartmentId,
        AVG(Salary) AS AvgSal
    FROM Employees
    GROUP BY DepartmentId
)
SELECT TOP 3 d.DepartmentName, da.AvgSal
FROM DeptAvg da
JOIN Departments d ON d.DepartmentId = da.DepartmentId
ORDER BY da.AvgSal DESC;
```

### Результат

CTE-версия возвращает тот же результат, что и подзапрос.  
Читаемость выше, особенно при нескольких уровнях.

### Вывод

CTE делает сложные запросы значительно понятнее.

---

## Task 26 — CASE: условная логика в SELECT

### SQL

```sql
SELECT
    EmployeeName,
    Salary,
    CASE
        WHEN Salary > 60000 THEN 'High'
        WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
        ELSE 'Low'
    END AS SalaryLevel,
    HireDate,
    CASE
        WHEN HireDate < '2020-01-01' THEN 'Senior'
        WHEN HireDate BETWEEN '2020-01-01' AND '2022-12-31' THEN 'Mid'
        ELSE 'Junior'
    END AS Tenure
FROM Employees
ORDER BY Salary DESC;
```

### Результат

Все категории назначены корректно, NULL отсутствуют.

### Вывод

CASE — стандартный способ добавить бизнес-логику прямо в SELECT.

---

## Task 27 — Работа с датами: DATEADD, DATEDIFF, FORMAT

### SQL

```sql
SELECT
    EmployeeName,
    HireDate,
    DATEDIFF(YEAR, HireDate, GETDATE()) AS YearsOfService,
    DATEDIFF(MONTH, HireDate, GETDATE()) AS MonthsOfService,
    DATEADD(YEAR, 1, HireDate) AS OneYearLater,
    FORMAT(HireDate, 'dd.MM.yyyy') AS FormattedHireDate
FROM Employees
ORDER BY HireDate;
```

### Результат

Стаж в годах и месяцах корректен.  
Формат даты — `dd.MM.yyyy`.  
DATEADD добавляет ровно 1 год.

### Вывод

Функции работы с датами очень удобны для аналитики стажа и отчётов.

---

## Задания 28–30 (C# + SQL)

См. папку `database/csharp/`.

Кратко:

- **28**: подключение через `Microsoft.Data.SqlClient`, `OpenAsync`, `SqlDataReader`.
- **29**: параметризованный `INSERT` (`@name`, `@salary`, `@deptId`).
- **30**: отчёт по отделам с выравниванием в консоли.

Строка подключения берётся **только** из переменной окружения `PRACTICE_DB_CONNECTION`.
