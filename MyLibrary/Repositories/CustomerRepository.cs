using MyLibrary.Model;

namespace MyLibrary.Repositories;

public class CustomerRepository
{
    // Starting from 5 for demonstration purposes
    
    
    private List<RestaurantMenuItem> _customer = new List<RestaurantMenuItem>();
    private static int nextId = 1;
    
    //dette er ejens liste af madvare hvilke kan blive tilføjet senere hen. 
   public CustomerRepository()
    {
        // tabels = orders ----- table = class1
        _customer.Add(new RestaurantMenuItem() { Id = nextId++, Name = "dragonspice", Description = "shushi rolls 4 pieces", Price = 20, Stock = 30 });
        _customer.Add(new RestaurantMenuItem() { Id = nextId++, Name = "multishushi", Description = "delecious rolls with 8 pieces of sushi", Price = 15, Stock = 25 });
    }
    
   
   public List<RestaurantMenuItem> GetAllMenu()
    {
        return _customer ;
    }
    
   public RestaurantMenuItem? GetById(int id)
   {   
       
       var food = _customer.FirstOrDefault(o => o.Id == id);
       return food; 
   }
   
   
    
    public RestaurantMenuItem AddOrder(RestaurantMenuItem order)
    {
        if (order == null)
        {
            throw new ArgumentNullException(nameof(order), "Order cannot be null.");
        }
        
        order.Id = nextId++;
        _customer.Add(order);
        return order;
    }
    
    
    public bool DeleteOrder(int id)
    {
        var order = GetById(id);
        if (order == null)
        {
            return false; // Order not found
        }
        
        _customer.Remove(order);
        return true;
    }
}
   