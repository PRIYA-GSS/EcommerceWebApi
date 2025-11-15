namespace EcommerceWebApi.Model
{
    public class Cart
    {
        public int Id { get; set; }

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }

        // Navigation
        public ICollection<CartItem>? CartItems { get; set; }
    }
}
