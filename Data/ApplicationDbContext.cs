using BloomAgenda.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BloomAgenda.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<TodoItem> TodoItems { get; set; } = default!;
        public DbSet<AgendaEvent> AgendaEvents { get; set; } = default!;
        public DbSet<Note> Notes { get; set; } = default!;
    }
 }
