namespace Assignment.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }

        public Customer? Customer { get; set; } // Navigation property
        public ICollection<OrderItem>? OrderItems { get; set; } // Navigation property
    }
}