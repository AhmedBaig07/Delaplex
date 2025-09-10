using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Delaplex.Models;

namespace Delaplex.Data
{
    public class DelaplexContext : DbContext
    {
        public DelaplexContext (DbContextOptions<DelaplexContext> options)
            : base(options)
        {
        }

        public DbSet<Delaplex.Models.Patient> Patient { get; set; } = default!;
        public DbSet<Delaplex.Models.Medical_records> Medical_records { get; set; } = default!;
        public DbSet<Delaplex.Models.Appointments> Appointments { get; set; } = default!;
    }
}
