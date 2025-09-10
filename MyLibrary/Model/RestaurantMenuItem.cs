namespace MyLibrary.Model;

public class RestaurantMenuItem
{
    
    private int categoryId; //FK
    private string? _name;
    private string? _description;
    private int _price;
    private int _stock;
    
    
    public int Id { get; set; } //PK
    
    // FOOD is required, so it cannot be null or empty
    public string? Name 
    {
        get => _name;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(nameof(value), "Name cannot be null or empty.");
            }
            _name = value;
        }
    }
 
    public string? Description 
    {
        get => _description;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(nameof(value), "Name cannot be null or empty.");
            } 
            _description= value;
        }
        
    }
    
    public int Price 
    {
        get => _price;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value),"Price cannot be negative.");
            }
            _price = value;
        }
    }
    
    
    public int Stock
    {
        get => _stock;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value),"Count cannot be negative.");
            }
            _stock = value;
        }
    }
    
    
    
    public int MenuCategoryId { get; set; }
    
    //pulic MenuKategori? MenuKategori { get; set; }
    
    
}
