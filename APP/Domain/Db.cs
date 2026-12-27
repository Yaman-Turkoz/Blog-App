using Microsoft.EntityFrameworkCore;

namespace APP.Domain
{
    public class Db : DbContext
    {
        public DbSet<Blog> Blogs { get; set; }

        public DbSet<Tag> Tags { get; set; }

        public DbSet<BlogTag> BlogTags { get; set; }

        // Users table
        public DbSet<User> Users { get; set; }

        // Roles table
        public DbSet<Role> Roles { get; set; }

        // UserRoles table
        public DbSet<UserRole> UserRoles { get; set; }

        // Statuses table
        public DbSet<Status> Statuses { get; set; }

        public Db(DbContextOptions options) : base(options)
        {
        }
    }
}