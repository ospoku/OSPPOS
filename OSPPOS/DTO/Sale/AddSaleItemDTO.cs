namespace OSPPOS.DTO.Sale
{
    public class AddSaleItemDTO
    {
        public int ProductId { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; } = 0;
    }
}
