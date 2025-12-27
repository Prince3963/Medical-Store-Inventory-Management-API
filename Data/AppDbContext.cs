using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Medical_Store_Inventory_Management_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Medical_Store_Inventory_Management_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option)
        {            
        }

        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Purchase> Purchase { get; set; }
        public DbSet<Batch> Batch { get; set; }
        public DbSet<SalesEntry> salesEntries   { get; set; }

    }
}

