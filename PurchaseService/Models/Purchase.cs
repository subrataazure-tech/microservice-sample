using System.ComponentModel.DataAnnotations;

namespace PurchaseService.Models
{
    public class Purchase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid OrderId { get; set; }
        public string CustomerName { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
