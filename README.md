# Репозиторій і CRUD на EF Core (явне завантаження)

Навчальна версія бази даних для курсового проєкту: 6 таблиць, клас-репозиторій з CRUD та явне завантаження зв'язаних даних замість жадібного (`Include`).

## Таблиці

`User`, `Category`, `Product`, `Order`, `OrderItem`, `Review`.

Зв'язки:
- `Category` 1 — N `Product`
- `User` 1 — N `Order`, `User` 1 — N `Review`
- `Order` 1 — N `OrderItem`, `Product` 1 — N `OrderItem`
- `Product` 1 — N `Review`

## Репозиторій

Клас `Repository<T>` ([Repositories/Repository.cs](Repositories/Repository.cs)):
- `Add` — Create
- `GetById`, `GetAll` — Read
- `Update` — Update
- `Delete` — Delete

## Явне завантаження замість жадібного

Методи читання не використовують `Include`. Зв'язані дані підвантажуються тільки тоді, коли вони потрібні:

```csharp
orders.LoadCollection(order, x => x.Items);   // Entry(order).Collection(x => x.Items).Load()
orders.LoadReference(order, x => x.User);     // Entry(order).Reference(x => x.User).Load()
```

У консолі видно різницю: до `Load()` у замовлення 0 позицій і користувач `null`, після `Load()` дані з'являються.

## Запуск

База даних — SQLite, файл `shop.db` створюється при запуску.

```
dotnet run
```

Якщо немає .NET SDK, можна запустити через Docker:

```
docker run --rm -v "${PWD}:/app" -w /app mcr.microsoft.com/dotnet/sdk:9.0 dotnet run
```

## Результат

![Консоль](docs/console.png)
