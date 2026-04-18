# Карта соответствия требованиям экзамена

Дата формирования: 18.04.2026.

## 1. Источники
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Задание.docx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Описание.docx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\требование к приложению.docx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Marc.xlsx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Шаблон.vsdx`

## 2. Соответствие по блокам задания

| Блок | Требование | Статус | Подтверждение |
|---|---|---|---|
| Диаграммы | Activity, Use Case, ER, DFD, Class; форматы `.vsdx` и `.pdf` | Выполнено | `Docs/Diagrams/Activity_user.vsdx`, `Docs/Diagrams/Activity_user.pdf`, `Docs/Diagrams/UseCase_user.vsdx`, `Docs/Diagrams/ER_user.vsdx`, `Docs/Diagrams/DFD_user.vsdx`, `Docs/Diagrams/Class_user.vsdx` |
| База данных | Проектирование БД, 3НФ, PK, автоинкремент, связи | Выполнено | `Sql/01_schema.sql` |
| Табель данных | Данные для таблиц, минимум 10 записей | Выполнено | `Sql/02_seed_10_rows.sql` |
| Приложение | Список (постранично), сортировка, редактирование, фиксация времени, добавление | Выполнено | `MainWindow.axaml.cs`, `Services/LastModifiedService.cs` |
| Тестирование | Unit test для времени изменения + 25 тест-кейсов | Выполнено | `Tests/ZarinaAvaloniaApplication.Tests`, `Tests/LastModifiedUnitTest.md`, `Docs/TestCases.md` |
| Обучающая документация | Руководство пользователя и спецификация | Выполнено | `Docs/UserGuide.md`, `Docs/Specification.md` |
| Фиксация в репозитории | Наличие структурированного набора артефактов | Выполнено | `Docs/README.md` |

## 3. Соответствие нефункциональным требованиям

| Требование | Статус | Подтверждение |
|---|---|---|
| Строгая иерархия проекта | Выполнено | Структура каталогов `Data`, `Models`, `Services`, `Sql`, `Docs`, `Tests` |
| Фиксированный размер окна | Выполнено | `MainWindow.axaml` |
| Открытие окна по центру | Выполнено | `MainWindow.axaml` |
| Кнопки закрытия/сворачивания не системные | Выполнено | `MainWindow.axaml`, `MainWindow.axaml.cs` |
| Подтверждение перед закрытием | Выполнено | `MainWindow.axaml.cs` |
| Соблюдение camelCase | Выполнено | Локальные переменные/параметры в `MainWindow.axaml.cs`; публичные элементы — PascalCase по C# |

## 4. Соответствие функциональным требованиям из описания

| Требование из описания | Статус | Подтверждение |
|---|---|---|
| Авторизация и регистрация пользователя | Выполнено | `LoginWindow.axaml`, `MainWindow.axaml.cs` |
| Просмотр и пополнение баланса | Выполнено | `MainWindow.axaml.cs` |
| Запись на конкретную услугу к конкретному мастеру | Выполнено | `MainWindow.axaml.cs`, таблица `appointments` |
| Получение номера очереди | Выполнено | `MainWindow.axaml.cs` (`QueueNumber`) |
| Отзыв про услугу/мастера | Выполнено | `MainWindow.axaml.cs`, таблица `reviews` |
| Модератор: добавление/изменение услуг | Выполнено | `MainWindow.axaml.cs` |
| Модератор: привязка/отвязка услуги к мастеру | Выполнено | `MainWindow.axaml.cs`, `master_services` |
| Модератор: повышение квалификации мастера | Выполнено | `qualification_requests`, `MainWindow.axaml.cs` |
| Админ: редактирование пользователей, добавление сотрудников | Выполнено | `MainWindow.axaml.cs`, таблица `users` |
| Мастер: просмотр записей и заявка на повышение | Выполнено | `MainWindow.axaml.cs`, `qualification_requests` |
| Фиксация `updated_at` при изменениях | Выполнено | `Services/LastModifiedService.cs`, `Data/AppDbContext.cs` |
| Услуги по кастомизации и косплею | Выполнено | `Sql/02_seed_10_rows.sql` (`service_types`, `services`) |
| Наличие праздничных услуг | Выполнено | `Sql/02_seed_10_rows.sql` (`is_holiday`) |
| Коллекции: Аниме/Новый год/Хэллоуин/Киберпанк/Нуар | Выполнено | `Sql/02_seed_10_rows.sql` (`collections`) |

## 5. Актуальные результаты проверки
- `dotnet build --no-restore` — успешно (18.04.2026).
- `dotnet test Tests/ZarinaAvaloniaApplication.Tests/ZarinaAvaloniaApplication.Tests.csproj --no-restore` — 5/5 тестов (18.04.2026).
