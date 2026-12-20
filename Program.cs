using ShopRepository;
using ShopRepository.Models;
using ShopRepository.Repositories;

var path = Path.Combine(AppContext.BaseDirectory, "shop.db");
if (File.Exists(path)) File.Delete(path);

using var db = new ShopContext(path);
db.Database.EnsureCreated();

var users = new Repository<User>(db);
var categories = new Repository<Category>(db);
var products = new Repository<Product>(db);
var orders = new Repository<Order>(db);
var items = new Repository<OrderItem>(db);
var reviews = new Repository<Review>(db);

Console.WriteLine("=== CREATE ===");
var cat = categories.Add(new Category { Name = "Книги" });
var p1 = products.Add(new Product { Name = "C# для початківців", Price = 350, CategoryId = cat.Id });
var p2 = products.Add(new Product { Name = "SQL у прикладах", Price = 280, CategoryId = cat.Id });
var u = users.Add(new User { Name = "Іван Петренко", Email = "ivan@example.com" });
var o = orders.Add(new Order { UserId = u.Id, CreatedAt = new DateTime(2026, 12, 20) });
items.Add(new OrderItem { OrderId = o.Id, ProductId = p1.Id, Quantity = 2 });
items.Add(new OrderItem { OrderId = o.Id, ProductId = p2.Id, Quantity = 1 });
reviews.Add(new Review { UserId = u.Id, ProductId = p1.Id, Rating = 5, Text = "Дуже зрозуміла книга" });
Console.WriteLine($"Додано: категорій {categories.GetAll().Count}, товарів {products.GetAll().Count}, " +
                  $"користувачів {users.GetAll().Count}, замовлень {orders.GetAll().Count}, " +
                  $"позицій {items.GetAll().Count}, відгуків {reviews.GetAll().Count}");

Console.WriteLine("\n=== READ (явне завантаження, без Include) ===");
// Нові контексти, щоб нічого не було в кеші і явне завантаження було видно.
using var db2 = new ShopContext(path);
var orders2 = new Repository<Order>(db2);
var items2 = new Repository<OrderItem>(db2);
var products2 = new Repository<Product>(db2);
var order = orders2.GetById(o.Id)!;
Console.WriteLine($"Замовлення №{order.Id}: позицій до Load = {order.Items.Count}, користувач = {(order.User == null ? "null" : order.User.Name)}");
orders2.LoadCollection(order, x => x.Items);
orders2.LoadReference(order, x => x.User);
Console.WriteLine($"Після Load(): позицій = {order.Items.Count}, користувач = {order.User!.Name}");
foreach (var it in order.Items)
{
    items2.LoadReference(it, x => x.Product);
    Console.WriteLine($"  {it.Product!.Name} x{it.Quantity} = {it.Product.Price * it.Quantity} грн");
}
var product = products2.GetById(p1.Id)!;
products2.LoadCollection(product, x => x.Reviews);
Console.WriteLine($"Відгуків про \"{product.Name}\": {product.Reviews.Count}, оцінка {product.Reviews[0].Rating}");

Console.WriteLine("\n=== UPDATE ===");
p2.Price = 300;
products.Update(p2);
Console.WriteLine($"Нова ціна \"{products.GetById(p2.Id)!.Name}\": {products.GetById(p2.Id)!.Price} грн");

Console.WriteLine("\n=== DELETE ===");
reviews.Delete(reviews.GetAll()[0].Id);
Console.WriteLine($"Відгуків після видалення: {reviews.GetAll().Count}");
Console.WriteLine("\nГотово.");