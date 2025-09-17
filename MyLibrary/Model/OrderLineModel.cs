// MyLibrary/Model/OrderLine.cs
namespace MyLibrary.Model;

public class OrderLineModel
{
    public int Id { get; set; }

    // REQUIRED: FK back to Order for the 1..* relation
    public int OrderId { get; set; }

    // FK to menu item
    public int MenuItemId { get; set; }

    private int _qty;
    public int Qty
    {
        get => _qty;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be greater than zero.");
            _qty = value;
        }
    }

    private string _name = null!;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentOutOfRangeException(nameof(value), "Name cannot be null or empty.");
            _name = value.Trim();
        }
    }

    private int _unitPrice;
    public int UnitPrice
    {
        get => _unitPrice;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "UnitPrice must be greater than zero.");
            _unitPrice = value;
        }
    }

    public int LineTotal => UnitPrice * Qty;
}