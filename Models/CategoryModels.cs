namespace ProductCatalog.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CategoriesResponse
{
    public IEnumerable<Category> Categories { get; set; } = [];
}
