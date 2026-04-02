using Service.Models;

public class Admin : User
{
    public List<Category> Categories { get; set; } = new List<Category>();
    private Dictionary<int, Category> categoryLookup = new Dictionary<int, Category>();
    
    public Admin(string name) : base(name) { }

    // Видалення будь-якої послуги із системи
    public bool DeleteAnyOrder(Order order, List<Order> orders)
    {
        if (order == null || orders == null || !orders.Contains(order))
            return false;

        orders.Remove(order);
        return !orders.Contains(order);
    }

    // Додавання категорії послуг
    public bool AddCategory(Category category)
    {
        if (category == null || string.IsNullOrWhiteSpace(category.Name))
            return false;

        if (Categories.Any(c => c.Id == category.Id))
            return false;

        Categories.Add(category);
        categoryLookup[category.Id] = category;
        return true;
    }

    // Редагування категорії послуг
    public bool EditCategory(Category category)
    {
        if (category == null || string.IsNullOrWhiteSpace(category.Name))
            return false;

        var existingCategory = Categories.FirstOrDefault(c => c.Id == category.Id);
        if (existingCategory == null)
            return false;

        existingCategory.Name = category.Name;
        existingCategory.Description = category.Description;
        return true;
    }

    // Видалення категорії послуг
    public bool DeleteCategory(Category category)
    {
        if (category == null)
            return false;

        var existingCategory = Categories.FirstOrDefault(c => c.Id == category.Id);
        if (existingCategory == null)
            return false;

        Categories.Remove(existingCategory);
        categoryLookup.Remove(category.Id);

        if (Categories.Contains(existingCategory))
        {
            return false;
        }

        return true;
    }

    // Блокування користувача
    public bool BlockUser(User user)
    {
        if (user == null)
            return false;

        if (user.IsBlocked)
            return false;

        user.IsBlocked = true;
        return true;
    }

    // Розблокування користувача
    public bool UnblockUser(User user)
    {
        if (user == null)
            return false;

        if (!user.IsBlocked)
            return false;

        user.IsBlocked = false;
        return true;
    }
}