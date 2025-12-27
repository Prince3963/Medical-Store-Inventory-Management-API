using System.Threading.Tasks;
using Medical_Store_Inventory_Management_API.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Store_Inventory_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public ReportController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("batchWiseAndStockWise")]
        public  async Task<IActionResult> GetBatchWiseStock()
        {
            var result = await dbContext.Batch
                .Select(b => new
                {
                    MedicineName = b.Medicine.Name,
                    b.BatchNumber,
                    b.ExpiryDate,
                    b.Quantity
                }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("expiryWiseAndStockWise")]
        public async Task<IActionResult> GetExpiryWiseStock()
        {
            var result = await dbContext.Batch
                .OrderBy(b => b.ExpiryDate)
                .Select(b => new
                {
                    MedicineName = b.Medicine.Name,
                    b.BatchNumber,
                    b.ExpiryDate,
                    b.Quantity
                }).ToListAsync();

            return Ok(result);
        }
    }
}
