using AiCommerce.Domain.Entities;
using AiCommerce.Domain.Discounts;
using AiCommerce.Domain.Interfaces;

var category = new Category("Electronics");

var product = new Product(
    "Mechanical Keyboard",
    2490m,
    10,
    category.Id
);

Console.WriteLine("=== Product Information ===");

Console.WriteLine($"ID: {product.Id}");
Console.WriteLine($"Name: {product.Name}");
Console.WriteLine($"Price: {product.Price}");
Console.WriteLine($"Stock: {product.Stock}");

product.ChangePrice(1990m);
product.IncreaseStock(5);
product.DecreaseStock(3);

Console.WriteLine("\n=== Updated Product ===");

Console.WriteLine($"Name: {product.Name}");
Console.WriteLine($"Price: {product.Price}");
Console.WriteLine($"Stock: {product.Stock}");
Console.WriteLine($"In Stock: {product.IsInStock()}");

Console.WriteLine("\n=== Test Invalid Stock ===");

try
{
    product.DecreaseStock(100);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

Console.WriteLine($"Current Stock: {product.Stock}");

Console.WriteLine("\n=== Create Order ===");

var mouse = new Product(
    "Wireless Mouse",
    1290m,
    20,
    category.Id
);

var order = new Order();

order.AddProduct(product, 2);
order.AddProduct(mouse, 1);

foreach (var item in order.Items)
{
    Console.WriteLine(
        $"{item.ProductName} x {item.Quantity} = {item.Subtotal}"
    );
}

Console.WriteLine($"Total: {order.Total} THB");

product.ChangePrice(3990m);

Console.WriteLine($"Current Product Price: {product.Price}");
Console.WriteLine($"Original Order Total: {order.Total}");

Console.WriteLine("\n=== Discount System ===");

IDiscountPolicy percentage = new PercentageDiscount(10);

IDiscountPolicy fixedDiscount = new FixedDiscount(500m);

Console.WriteLine($"Original Total: {order.Total}");

Console.WriteLine(
    $"10% Discount: {order.CalculateTotal(percentage)}"
);

Console.WriteLine(
    $"500 THB Discount: {order.CalculateTotal(fixedDiscount)}"
);