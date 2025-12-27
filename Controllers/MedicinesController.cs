using Medical_Store_Inventory_Management_API.Data;
using Medical_Store_Inventory_Management_API.DTOs;
using Medical_Store_Inventory_Management_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Store_Inventory_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public MedicinesController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        [Route("addMedicines")]
        public async Task<IActionResult> addMedicines([FromForm] MedicineDTO medicine)
        {
            try
            {
                var result = new Medicine
                {
                    Name = medicine.Name,
                    Manufacturer = medicine.Manufacturer,
                };

                await dbContext.Medicines.AddAsync(result);
                await dbContext.SaveChangesAsync();

                return Ok(result);
            }catch (Exception ex)
            {
                return StatusCode(500, ex.Message); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> getAllMedicines()
        {
            var result = await dbContext.Medicines.ToListAsync();
            return Ok(result);
        }

    }
}
