using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medical_Store_Inventory_Management_API.Models
{
    public class SalesEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int MedicineId { get; set; }
        public string? BatchNumber { get; set; }
        public int Quantity { get; set; }
        public DateTime SalesDate { get; set; } = DateTime.Now;
    }
}
