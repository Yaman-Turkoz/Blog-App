using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Globalization;

namespace APP.Domain
{
    // Provides a factory for creating Db instances at design time.
    // This is used by Entity Framework (EF) tools such as
    // migrations to construct the database context when the
    // application is not running.
    // This class may need to be created if there are any exceptions
    // during Scaffolding.
    public class DbFactory : IDesignTimeDbContextFactory<Db>
    {
        // The connection string in the configuration file
        // (appsettings.json).
        const string CONNECTIONSTRING = "data source=DB.db";

        // Creates a new instance of the Db type using the connection
        // string. This method is called by EF tooling at design time.
        public Db CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<Db>();
            optionsBuilder.UseSqlite(CONNECTIONSTRING);
            return new Db(optionsBuilder.Options);
        }

        // Seeds the database tables
        public void SeedDb()
        {
            var db = CreateDbContext(null);

            // Delete existing data
            var blogTags = db.BlogTags.ToList();
            db.BlogTags.RemoveRange(blogTags);
            var blogs = db.Blogs.ToList();
            db.Blogs.RemoveRange(blogs);
            var tags = db.Tags.ToList();
            db.Tags.RemoveRange(tags);
            var userRoles = db.UserRoles.ToList();
            db.UserRoles.RemoveRange(userRoles);
            var roles = db.Roles.ToList();
            db.Roles.RemoveRange(roles);
            var users = db.Users.ToList();
            db.Users.RemoveRange(users);
            var statuses = db.Statuses.ToList();
            db.Statuses.RemoveRange(statuses);

            // IDs will start from 1
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='BlogTags'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Blogs'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Tags'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='UserRoles'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Roles'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Users'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Statuses'");

            // Insert new data
            var role = new Role() { Name = "Admin" };
            db.Roles.Add(role);
            role = new Role { Name = "User" };
            db.Roles.Add(role);
            db.SaveChanges(); // commit changes to the database
            // Statuses with Users
            db.Statuses.Add(new Status
            {
                Title = "Active",
                Users = new List<User>
                {
                    new User
                    {
                        UserName = "admin",
                        Password = "admin",
                        RegistrationDate = new DateTime(
                            2026, 7, 16, 20, 57, 45),
                        UserRoles = new List<UserRole>
                        {
                            new UserRole { RoleId = db.Roles.Single(
                                r => r.Name == "Admin").Id }
                        }
                    },
                    new User
                    {
                        UserName = "user",
                        Password = "user",
                        RegistrationDate = DateTime.Parse(
                            "07/16/2026 20:58:13", new CultureInfo("en-US")),
                        UserRoles = new List<UserRole>
                        {
                            new UserRole { RoleId = db.Roles.Single(
                                r => r.Name == "User").Id }
                        }
                    }
                }
            });
            db.Statuses.Add(new Status { Title = "Inactive" });
            db.SaveChanges();

            // Tags
            db.Tags.Add(new Tag { Name = "C#" });
            db.Tags.Add(new Tag { Name = "ASP.NET Core" });
            db.Tags.Add(new Tag { Name = "Entity Framework" });
            db.Tags.Add(new Tag { Name = "SQLite" });
            db.SaveChanges();

            // Blogs with BlogTags
            var adminUser = db.Users.Single(u => u.UserName == "admin");
            var regularUser = db.Users.Single(u => u.UserName == "user");

            db.Blogs.Add(new Blog
            {
                Title = "Getting Started with ASP.NET Core MVC",
                Content = "Introduction to N-Layered Architecture, controllers, and Razor views in .NET 8.",
                Rating = 9.5m,
                PublishDate = new DateTime(2026, 11, 10, 10, 0, 0),
                IsArchived = false,
                UserName = adminUser.UserName,
                UserId = adminUser.Id,
                BlogTags = new List<BlogTag>
                {
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "C#").Id },
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "ASP.NET Core").Id }
                }
            });
            db.Blogs.Add(new Blog
            {
                Title = "Entity Framework Core Code First",
                Content = "Managing entities, DbContext, migrations, and SQLite databases with EF Core.",
                Rating = 8.5m,
                PublishDate = new DateTime(2026, 11, 15, 14, 30, 0),
                IsArchived = false,
                UserName = adminUser.UserName,
                UserId = adminUser.Id,
                BlogTags = new List<BlogTag>
                {
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "C#").Id },
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "Entity Framework").Id },
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "SQLite").Id }
                }
            });
            db.Blogs.Add(new Blog
            {
                Title = "Cookie Authentication in .NET 8",
                Content = "Implementing login, logout, registration, and role-based authorization with cookies.",
                Rating = 9.0m,
                PublishDate = new DateTime(2026, 12, 1, 9, 15, 0),
                IsArchived = false,
                UserName = regularUser.UserName,
                UserId = regularUser.Id,
                BlogTags = new List<BlogTag>
                {
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "ASP.NET Core").Id }
                }
            });
            db.Blogs.Add(new Blog
            {
                Title = "Session Management Basics",
                Content = "Storing and retrieving temporary blog lists in ASP.NET Core session.",
                Rating = 7.0m,
                PublishDate = new DateTime(2026, 12, 10, 16, 45, 0),
                IsArchived = true,
                UserName = regularUser.UserName,
                UserId = regularUser.Id,
                BlogTags = new List<BlogTag>
                {
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "C#").Id },
                    new BlogTag { TagId = db.Tags.Single(t => t.Name == "ASP.NET Core").Id }
                }
            });
            db.SaveChanges();
        }
    }
}