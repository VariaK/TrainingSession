using LibManageModelLibrary.Models;
using LibManageModelLibrary.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibManageDALLibrary.Contexts
{
  public class LibraryContext : DbContext
  {
    public LibraryContext()
    {
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
      optionsBuilder.UseNpgsql(
          "Host=localhost;Port=5432;Database=library;Username=postgres;Password=root"
      );
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<MembershipType> MembershipTypes { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<BookCategory> BookCategories { get; set; }
    public DbSet<BookCopy> BookCopies { get; set; }
    public DbSet<Borrowing> Borrowings { get; set; }
    public DbSet<FinePayment> FinePayments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

      modelBuilder.Entity<User>(u =>
      {
        u.HasKey(u => u.UserId)
         .HasName("PK_UserId");

        u.Property(u => u.Username)
         .IsRequired()
         .HasMaxLength(50);

        u.Property(u => u.Password)
         .IsRequired()
         .HasMaxLength(100);

        u.HasIndex(u => u.Username)
         .IsUnique();

        u.HasOne(u => u.Member)
         .WithOne(m => m.User)
         .HasForeignKey<User>(u => u.MemberId)
         .OnDelete(DeleteBehavior.Restrict);

        // Seed Admin

        u.HasData(
            new User()
            {
              UserId = 1,
              Username = "admin",
              Password = "admin123",
              Role = UserRole.Admin,
              MemberId = null
            }
        );
      });
      modelBuilder.Entity<MembershipType>(mt =>
      {
        mt.HasKey(mt => mt.MembershipTypeId)
                .HasName("PK_MembershipTypeId");

        mt.Property(mt => mt.Membership_Name)
                .IsRequired()
                .HasMaxLength(50);

        mt.HasData(
                  new MembershipType()
                  {
                    MembershipTypeId = 1,
                    Membership_Name = "Basic",
                    MaxBorrowBooks = 2,
                    MaxBorrowDays = 7
                  },

                  new MembershipType()
                  {
                    MembershipTypeId = 2,
                    Membership_Name = "Student",
                    MaxBorrowBooks = 3,
                    MaxBorrowDays = 10
                  },

                  new MembershipType()
                  {
                    MembershipTypeId = 3,
                    Membership_Name = "Premium",
                    MaxBorrowBooks = 5,
                    MaxBorrowDays = 15
                  }
                  );
      });

      modelBuilder.Entity<Member>(m =>
      {
        m.HasKey(m => m.MemberId)
               .HasName("PK_MemberId");

        m.Property(m => m.Member_Name)
               .IsRequired()
               .HasMaxLength(50);

        m.Property(m => m.Member_Email)
               .IsRequired()
               .HasMaxLength(30);

        m.Property(m => m.Member_Phone)
               .IsRequired()
               .HasMaxLength(10);

        m.HasIndex(m => m.Member_Email)
               .IsUnique();

        m.HasIndex(m => m.Member_Phone)
               .IsUnique();

        m.HasOne(m => m.MembershipType)
               .WithMany(mt => mt.Members)
               .HasForeignKey(m => m.MembershipTypeId)
               .HasConstraintName("FK_Member_MembershipType")
               .OnDelete(DeleteBehavior.Restrict);
      });

      modelBuilder.Entity<BookCategory>(bc =>
      {
        bc.HasKey(bc => bc.CategoryId)
                .HasName("PK_CategoryId");

        bc.Property(bc => bc.Category_Name)
                .IsRequired()
                .HasMaxLength(100);

        bc.Property(bc => bc.Description)
                .HasMaxLength(500);
      });
      modelBuilder.Entity<Book>(b =>
      {
        b.HasKey(b => b.BookId)
               .HasName("PK_BookId");

        b.Property(b => b.Title)
               .IsRequired()
               .HasMaxLength(200);

        b.Property(b => b.Author)
               .IsRequired()
               .HasMaxLength(100);

        b.Property(b => b.ISBN)
               .HasMaxLength(20);

        b.Property(b => b.Description)
               .HasMaxLength(1000);

        b.HasOne(b => b.Category)
               .WithMany(c => c.Books)
               .HasForeignKey(b => b.CategoryId)
               .HasConstraintName("FK_Book_Category")
               .OnDelete(DeleteBehavior.Restrict);
      });

      modelBuilder.Entity<BookCopy>(bc =>
      {
        bc.HasKey(bc => bc.CopyId)
                .HasName("PK_CopyId");

        bc.HasOne(bc => bc.Book)
                .WithMany(b => b.BookCopies)
                .HasForeignKey(bc => bc.BookId)
                .HasConstraintName("FK_BookCopy_Book")
                .OnDelete(DeleteBehavior.Restrict);
      });

      modelBuilder.Entity<Borrowing>(b =>
      {
        b.HasKey(b => b.BorrowingId)
               .HasName("PK_BorrowingId");

        b.Property(b => b.FineAmount)
               .HasColumnType("decimal(10,2)");

        b.HasOne(b => b.Member)
               .WithMany(m => m.Borrowings)
               .HasForeignKey(b => b.MemberId)
               .HasConstraintName("FK_Borrowing_Member")
               .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(b => b.BookCopy)
               .WithMany(bc => bc.Borrowings)
               .HasForeignKey(b => b.CopyId)
               .HasConstraintName("FK_Borrowing_BookCopy")
               .OnDelete(DeleteBehavior.Restrict);
      });

      modelBuilder.Entity<FinePayment>(fp =>
      {
        fp.HasKey(fp => fp.PaymentId)
                .HasName("PK_PaymentId");

        fp.Property(fp => fp.AmountPaid)
                .HasColumnType("decimal(10,2)");

        fp.Property(fp => fp.FineType)
                .HasConversion<int>();

        fp.Property(fp => fp.PaidStatus)
                .HasConversion<int>();

        fp.Property(fp => fp.Notes)
                .HasMaxLength(500);

        fp.HasOne(fp => fp.Member)
                .WithMany(m => m.FinePayments)
                .HasForeignKey(fp => fp.MemberId)
                .HasConstraintName("FK_FinePayment_Member")
                .OnDelete(DeleteBehavior.Restrict);

        fp.HasOne(fp => fp.Borrowing)
                .WithMany(b => b.FinePayments)
                .HasForeignKey(fp => fp.BorrowingId)
                .HasConstraintName("FK_FinePayment_Borrowing")
                .OnDelete(DeleteBehavior.Restrict);
      });
    }
  }
}