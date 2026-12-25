# Практикум по БД (Microsoft SQL Server)

## Структура

```
database/
├── init.sql                 # Идемпотентный скрипт создания БД + данные
├── sql-notes.md             # Решения заданий 1–27 с результатами
├── csharp/
│   └── PracticeDbApp/       # Задания 28–30 (C# + SqlClient)
│       ├── PracticeDbApp.csproj
│       └── Program.cs
└── README.md
```

## Быстрый старт

1. Установите **SQL Server** (Express / Developer) и **SSMS** или Azure Data Studio.
2. Выполните `init.sql` целиком (создаст `PracticeDB` и заполнит данными).
3. Откройте `sql-notes.md` — все запросы готовы к копированию.
4. Для заданий 28–30:

```bash
cd csharp/PracticeDbApp
dotnet restore
export PRACTICE_DB_CONNECTION="Server=localhost;Database=PracticeDB;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run
```

## Переменная окружения

`PRACTICE_DB_CONNECTION` — единственный способ передачи строки подключения.  
**Не коммитьте** её в репозиторий.

## Задания

| Уровень | Номера | Темы |
|---------|--------|------|
| 1. Базовый | 1–10 | DDL, INSERT, SELECT, WHERE, ORDER BY, агрегаты, GROUP BY, JOIN |
| 2. Средний | 11–20 | Self-join, подзапросы, EXISTS, UNION, UPDATE/DELETE, транзакции, VIEW, индексы |
| 3. Продвинутый | 21–30 | Процедуры, функции, оконные функции, CTE, CASE, даты, C# |

## Критерии готовности

- `init.sql` выполняется без ошибок с нуля.
- `sql-notes.md` содержит запросы + результаты + краткий вывод.
- C#-приложение подключается через переменную окружения и использует параметризованные запросы.
