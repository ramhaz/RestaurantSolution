namespace MyLibrary.Model;

public class Order
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public string TrackingCode { get; set; }
    public DateTime CreatedAt { get; set; }

    // ✅ List belongs here
    public List<OrderLine> OrderLines { get; private set; } = new List<OrderLine>();

    // Computed
    public int TotalPrice => OrderLines.Sum(line => line.LineTotal);
}

