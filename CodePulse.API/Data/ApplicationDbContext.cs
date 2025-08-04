using CodePulse.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Data
{
    public class ApplicationDbContext : DbContext // DbContext is coming from EF core nuget reference, it's the bridge between domain classes and db
    {
        public ApplicationDbContext( DbContextOptions<ApplicationDbContext> options ) : base( options ) {

        }

        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BlogImage> BlogImages { get; set; }
    }
}
