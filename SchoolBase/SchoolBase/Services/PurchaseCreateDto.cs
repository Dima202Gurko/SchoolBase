namespace SchoolBase.Services
{
    public class PurchaseCreateDto
    {
        public int ClientId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
