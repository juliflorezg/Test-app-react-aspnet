using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<TaskItem> TaskItems { get; set; }

    }
}
