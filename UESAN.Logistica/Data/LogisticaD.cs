using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UESAN.Logistica.Models;

    public class LogisticaD : DbContext
    {
        public LogisticaD (DbContextOptions<LogisticaD> options)
            : base(options)
        {
        }

        public DbSet<UESAN.Logistica.Models.Category> Category { get; set; } = default!;
    }
