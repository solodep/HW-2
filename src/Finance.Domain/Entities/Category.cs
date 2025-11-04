namespace Finance.Domain.Entities;

public class Category
{
    public Guid Id { get; }
    public CategoryType Type { get; }
    public string Name { get; private set; }

    public Category(Guid id, CategoryType type, string name)
    {
        Id = id;
        Type = type;
        Name = name;
    }

    public void Rename(string name) => Name = name;
}
