# Экзаменационный проект «Лавка Матье»

## Источники требований (из папки экзамен)
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Задание.docx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Описание.docx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\требование к приложению.docx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Marc.xlsx`
- `c:\Users\Zarina\Desktop\экзамен\2 квалик\Шаблон.vsdx`

## Готовая документация
- `Docs/Specification.md`, `Docs/Specification.docx`, `Docs/Specification.pdf`.
- `Docs/UserGuide.md`, `Docs/UserGuide.docx`, `Docs/UserGuide.pdf`.
- `Docs/TestCases.md`, `Docs/TestCases.docx`, `Docs/TestCases.pdf`.
- `Docs/ExamRequirementsTraceability.md`.
- `Docs/Diagrams/*.md`, `Docs/Diagrams/*.vsdx`, `Docs/Diagrams/*.pdf`.
- `Tests/LastModifiedUnitTest.md`.

## Состав данных и БД
- `Sql/01_schema.sql` — структура PostgreSQL (3НФ, PK, связи).
- `Sql/02_seed_10_rows.sql` — стартовые данные (10+ записей в ключевых таблицах).

## Техническая база
- .NET 8.
- Avalonia UI 11.
- PostgreSQL.
- Роли: `user`, `moderator`, `admin`, `master`.

## Последняя проверка (18.04.2026)
- `dotnet build --no-restore` — успешно.
- `dotnet test Tests/ZarinaAvaloniaApplication.Tests/ZarinaAvaloniaApplication.Tests.csproj --no-restore` — пройдено 5 из 5 тестов.
