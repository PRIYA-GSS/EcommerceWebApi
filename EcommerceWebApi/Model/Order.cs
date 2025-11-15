namespace EcommerceWebApi.Model
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } // Pending, Completed, Cancelled

        // Foreign Key
        public int UserId { get; set; }
        public User? User { get; set; }

        // Navigation
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
