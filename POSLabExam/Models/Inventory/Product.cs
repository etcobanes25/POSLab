namespace POSLabExam.Models.Inventory
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        public DateTime DateArrived { get; set; }
        public DateTime DateExpired { get; set; }

        public string BatchNumber { get; set; } = string.Empty;

       
        public Category? Category { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
