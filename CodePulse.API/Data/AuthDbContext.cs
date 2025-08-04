using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CodePulse.API.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var readerRoleId = new Guid("39260428-5b9d-425c-b4ef-e7fb87d0aa1d").ToString();
            var writerroleId = new Guid("48a5c37f-6904-4ef5-bae5-4394fa974255").ToString();

            //Create Reader and Writer roles
            var roles = new List<IdentityRole>()
            {
                new IdentityRole()
                {
                    Id = readerRoleId,
                    Name= "Reader",
                    ConcurrencyStamp = readerRoleId,
                    NormalizedName = "Reader".ToUpper()
                },
                new IdentityRole()
                {
                    Id = writerroleId,
                    Name= "Writer",
                    ConcurrencyStamp = writerroleId,
                    NormalizedName = "Writer".ToUpper()
                }
            }; 
            
            //Seed the Roles
            builder.Entity<IdentityRole>().HasData(roles);

            //Create an Admin user
            var adminUserId = new Guid("7004930a-407e-4461-974d-2840a156c102").ToString();
            var admin = new IdentityUser()
            {
                Id = adminUserId,
                UserName = "admin@bangbros.com",
                Email = "admin@bangbros.com",
                NormalizedEmail = "admin@bangbros.com".ToUpper(),
                NormalizedUserName = "admin@bangbros.com".ToUpper()
            };

            admin.PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(admin, "Admin@123");

            //Seed the Admin
            builder.Entity<IdentityUser>().HasData(admin);

            //Give Roles to Admin
            var adminRoles = new List<IdentityUserRole<string>>() //IdentityUserRole is like mapping table for IdentityRole and IdentityUser
            {
                new()
                {
                    UserId = adminUserId,
                    RoleId = readerRoleId,
                },
                new()
                {
                    UserId = adminUserId,
                    RoleId = writerroleId,
                }
            };

            //Seed the AdminRole
            builder.Entity<IdentityUserRole<string>>().HasData(adminRoles);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { 
            optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning)); 
        }

    }
}
