using Microsoft.EntityFrameworkCore;
using backendapi.Models;
using backendapi.models;

namespace backendapi.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions dbContextOptions)
        : base(dbContextOptions)
        {

        }

        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> Comments {get; set;}
    }
}