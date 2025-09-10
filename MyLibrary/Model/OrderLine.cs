namespace MyLibrary.Model;


    public class OrderLine
    {
        public int Id { get; set; }
        private int _tableNumber;
   
        private DateTime _orderedAt;

        public  int MenuItemId { get; set; } // FK til MenuItem.Id

    
        private int _qty;
        public int Qty
        {
            get => _qty;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be greater than zero.");
                }
                _qty = value;
            }
        }
    
        private string? _name;
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Name cannot be null or empty.");
                }

                _name = value;
            }
        }


        private int _unitPrice;

        public int UnitPrice
        {
            get => _unitPrice;
            set 
            {
                if (_unitPrice <= 0)
                {
                    throw new ArgumentNullException(nameof(_unitPrice), "UnitPrice cannot be null or empty.");
                }

                _unitPrice = value;
            }
            
        }
        
        
        public int LineTotal => UnitPrice * Qty;


        
        
        
    }
