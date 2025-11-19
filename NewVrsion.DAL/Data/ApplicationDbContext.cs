using Microsoft.EntityFrameworkCore;
using NewVrsion.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewVrsion.DAL.Data
{
    public class ApplicationDbContext
    : DbContext
    {
      public DbSet<Category> Categories { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
    }
}
