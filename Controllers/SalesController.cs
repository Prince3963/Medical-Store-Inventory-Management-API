using Medical_Store_Inventory_Management_API.Data;
using Medical_Store_Inventory_Management_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Store_Inventory_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public SalesController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        // database ma Sales entery ne purchase entry pn padvi joi a
        [HttpPost]
        [Route("addSales")]
        public async Task<IActionResult> addSales([FromForm] SalesEntry sales)
        {
            try
            {

                // batch na related medicine sodhi
                var batch = dbContext.Batch
                    .FirstOrDefault(b => b.MedicineId == sales.MedicineId && b.BatchNumber == sales.BatchNumber);

                // jo batch null hoi to
                if (batch == null)
                {
                    return NotFound("This batch is not found");
                }

                // Stock ma 6e k ni 
                if (batch.Quantity < sales.Quantity)
                {
                    return NotFound("Stock is not availabel");
                }

                // Entry padi atle stock khali karyo 
                batch.Quantity -= sales.Quantity;


                await dbContext.salesEntries.AddAsync(sales);
                await dbContext.SaveChangesAsync();
                return Ok("Sale processed successfully");
            }catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }
    }
}
