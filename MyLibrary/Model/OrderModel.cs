namespace MyLibrary.Model;

public class OrderModel
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public string TrackingCode { get; set; }
    public DateTime CreatedAt { get; set; }

    // ✅ List belongs here
    public List<OrderLineModel> OrderLines { get; private set; } = new List<OrderLineModel>();

    // Computed
    public int TotalPrice => OrderLines.Sum(line => line.LineTotal);
}

