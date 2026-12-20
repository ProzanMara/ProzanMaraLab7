using Microsoft.EntityFrameworkCore;

public class ShoppingListAPIContext(DbContextOptions<ShoppingListAPIContext> options) : DbContext(options)
{
    public DbSet<ShoppingListAPI.Models.ShopList> ShopList { get; set; } = default!;
}
