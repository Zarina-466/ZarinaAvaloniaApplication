# Unit test: LastModifiedService

Тестируется функция:
- `LastModifiedService.ResolveNextTimestamp(DateTime currentTimestamp, DateTime? now = null)`

## Проверки
1. Если `now > currentTimestamp`, возвращается `now`.
2. Если `now == currentTimestamp`, возвращается `currentTimestamp + 1ms`.
3. Если `now < currentTimestamp`, возвращается `currentTimestamp + 1ms`.
4. Если `now == null`, используется текущее время.
5. Возвращаемое значение всегда строго больше `currentTimestamp`.

## Пример псевдотеста
```csharp
var current = new DateTime(2026, 4, 18, 10, 0, 0);
var next1 = LastModifiedService.ResolveNextTimestamp(current, new DateTime(2026, 4, 18, 10, 1, 0));
var next2 = LastModifiedService.ResolveNextTimestamp(current, current);

Assert.True(next1 > current);
Assert.True(next2 > current);
```
