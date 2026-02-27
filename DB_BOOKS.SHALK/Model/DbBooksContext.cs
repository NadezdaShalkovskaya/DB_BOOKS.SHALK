using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DB_BOOKS.SHALK.Model;

public partial class DbBooksContext : DbContext
{
    public DbBooksContext()
    {
    }

    public DbBooksContext(DbContextOptions<DbBooksContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<PublishingHouse> PublishingHouses { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=DB_Books ;User ID=user11;Password=user11;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.CodeAuthor).HasName("PK__Authors__B66BEF2673FF4577");

            entity.Property(e => e.CodeAuthor)
                .ValueGeneratedNever()
                .HasColumnName("Code_author");
            entity.Property(e => e.Birthday).HasColumnType("datetime");
            entity.Property(e => e.NameAuthor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("name_author");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.CodeBook).HasName("PK__Books__62C119071B411A9F");

            entity.Property(e => e.CodeBook)
                .ValueGeneratedNever()
                .HasColumnName("Code_book");
            entity.Property(e => e.CodeAuthor).HasColumnName("Code_author");
            entity.Property(e => e.CodePublish).HasColumnName("Code_publish");
            entity.Property(e => e.TitleBook)
                .HasMaxLength(40)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Title_book");

            entity.HasOne(d => d.CodeAuthorNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodeAuthor)
                .HasConstraintName("FK__Books__Code_auth__3B75D760");

            entity.HasOne(d => d.CodePublishNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodePublish)
                .HasConstraintName("FK__Books__Code_publ__3C69FB99");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.CodeDelivery).HasName("PK__Deliveri__76AA043B7082DCA1");

            entity.Property(e => e.CodeDelivery)
                .ValueGeneratedNever()
                .HasColumnName("Code_delivery");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Inn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("INN");
            entity.Property(e => e.NameCompany)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_company");
            entity.Property(e => e.NameDelivery)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_delivery");
        });

        modelBuilder.Entity<PublishingHouse>(entity =>
        {
            entity.HasKey(e => e.CodePublish).HasName("PK__Publishi__565A668C3B3B11B2");

            entity.ToTable("Publishing_house");

            entity.Property(e => e.CodePublish)
                .ValueGeneratedNever()
                .HasColumnName("Code_publish");
            entity.Property(e => e.City)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Publish)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.CodePurchase).HasName("PK__Purchase__9EAF557739E88EDF");

            entity.Property(e => e.CodePurchase)
                .ValueGeneratedNever()
                .HasColumnName("Code_purchase");
            entity.Property(e => e.CodeBook).HasColumnName("Code_book");
            entity.Property(e => e.CodeDelivery).HasColumnName("Code_delivery");
            entity.Property(e => e.DateOrder)
                .HasColumnType("smalldatetime")
                .HasColumnName("Date_order");
            entity.Property(e => e.TypePurchase).HasColumnName("Type_purchase");

            entity.HasOne(d => d.CodeBookNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CodeBook)
                .HasConstraintName("FK__Purchases__Code___412EB0B6");

            entity.HasOne(d => d.CodeDeliveryNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CodeDelivery)
                .HasConstraintName("FK__Purchases__Code___4222D4EF");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
