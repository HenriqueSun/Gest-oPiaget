using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GestãoWeb.Models;

namespace GestãoWeb.Data
{
    public class GestãoWebContext : DbContext
    {
        public GestãoWebContext (DbContextOptions<GestãoWebContext> options)
            : base(options)
        {
        }

        public DbSet<GestãoWeb.Models.Aluno> Aluno { get; set; } = default!;
    }
}
