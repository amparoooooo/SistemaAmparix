using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SistemaAmparix.data.Modelos
{
    internal class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=DefaultConnection")
        {
        }
        public DbSet<Ventas> Ventas { get; set; }
    }
}
