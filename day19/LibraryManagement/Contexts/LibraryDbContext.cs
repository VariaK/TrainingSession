using LibraryManagement.Models;

using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Contexts
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
    }
}