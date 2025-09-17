// MyLibrary/Model/RestaurantMenuItem.cs
namespace MyLibrary.Model;

public class RestaurantMenuItemModel
{
    public int Id { get; set; } // PK

    // FK -> MenuKategori.Id
    public int MenuCategoryId { get; set; }

    private string _name = null!;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(value), "Name cannot be null or empty.");
            _name = value.Trim();
        }
    }

    private string? _description;
    public string? Description
    {
        get => _description;
        set => _description = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private int _price;
    public int Price
    {
        get => _price;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Price cannot be negative.");
            _price = value;
        }
    }

    private int _stock;
    public int Stock
    {
        get => _stock;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Stock cannot be negative.");
            _stock = value;
        }
    }
}