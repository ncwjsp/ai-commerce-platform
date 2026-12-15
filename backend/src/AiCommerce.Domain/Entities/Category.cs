namespace AiCommerce.Domain.Entities;

public class Category
{
    public Guid Id { get; }
    public string Name { get; private set; }

    public Category(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Category name is required.",
                nameof(name)
            );
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Category name is required.",
                nameof(name)
            );
        }

        Name = name.Trim();
    }
}