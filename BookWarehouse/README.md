# BookWarehouse — Складской учёт книг (учебная практика, Модуль 2)

Проект Windows Forms на C# (.NET 8) с базой данных PostgreSQL (вариант 2 —
связь «книги—авторы» «многие ко многим»). Код полностью соответствует
приложению Б отчёта.

## Состав проекта
- BookWarehouse.csproj, appsettings.json, Program.cs
- Models/ — Entity, Author, Book, Movement (StockMovement, MovementType),
  AppUser + роли (Administrator, Storekeeper, Manager), UserFactory,
  AccessGuard, Report (LowStockReport, InventoryReport)
- Services/Algorithms.cs — подпрограммы структурной обработки массива
- Data/ — Config, Db, LookupRepository, BookRepository, UserRepository,
  MovementRepository (Npgsql, параметризованные запросы)
- Forms/ — LoginForm, MainForm, BookEditForm, MovementForm, ReportForm,
  UsersForm, DashboardForm (+ файлы *.Designer.cs)

## Как запустить
1. Создайте базу данных, выполнив SQL-скрипт из приложения А отчёта
   (можно из файла SQL/seed из вашего pgAdmin-проекта модуля 1).
2. В файле appsettings.json укажите свой пароль пользователя book_app.
3. Откройте BookWarehouse.csproj в Visual Studio 2022 (или VS Code с
   .NET SDK 8) и нажмите F5. Либо из командной строки:
       dotnet run
   Если сборка выполняется не на Windows, добавьте свойство
   <EnableWindowsTargeting>true</EnableWindowsTargeting> в csproj.
4. Учётные записи для входа (пароли задаются при вставке пользователей;
   в БД хранится хэш SHA-256):
   admin / (ваш пароль)  — Администратор
   kladovshik / ...      — Кладовщик
   manager / ...         — Менеджер
   Пример вставки пользователя в psql:
       INSERT INTO users (login, password_hash, full_name, role_id)
       VALUES ('admin', encode(sha256('Admin123'::bytea,'UTF8'),'hex'),
               'Иванов И. И.', 1);

## Примечание
Файлы .Designer.cs создают элементы интерфейса программно; при желании их
можно перегенерировать конструктором форм Visual Studio (имена элементов
управления совпадают с кодом в .cs файлах).
