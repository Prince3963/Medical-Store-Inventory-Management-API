using Medical_Store_Inventory_Management_API.Data;
using Medical_Store_Inventory_Management_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace Medical_Store_Inventory_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public PurchaseController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        [Route("addPurchase")]
        public async Task<IActionResult> addPurchare([FromForm] Purchase purchase)
        {
            try
            {
                // purchase save kari
                await dbContext.Purchase.AddAsync(purchase);

                // Check kari k medicine 6e k ni 
                var medicineExists = await dbContext.Medicines.AnyAsync(m => m.Id == purchase.MedicineId);
                if (!medicineExists)
                    return BadRequest("Medicine does not exist");

                // batch na related medicine sodhi
                var batch = dbContext.Batch
                    .FirstOrDefault(b => b.MedicineId == purchase.MedicineId && b.BatchNumber == purchase.BatchNumber);

                if (batch == null)
                {
                    // Batch ma data add karya
                    batch = new Batch
                    {
                        MedicineId = purchase.MedicineId,
                        BatchNumber = purchase.BatchNumber,
                        ExpiryDate = purchase.ExpiryDate,
                        Quantity = purchase.Quantity,
                    };

                    dbContext.Batch.Add(batch);
                }
                else
                {
                    batch.Quantity += purchase.Quantity;
                }

                // save kari ne response mokl
                await dbContext.SaveChangesAsync();
                return Ok("Your medicine successfully purchased");
            }
            catch (Exception ex)
            {
                // ToString no use karva thi aakhi error sakrkhi rite male
                return StatusCode(500, ex.ToString()); 
            }
        }
    }
}
