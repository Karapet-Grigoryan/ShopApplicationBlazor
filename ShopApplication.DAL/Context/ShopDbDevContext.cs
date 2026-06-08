using Microsoft.EntityFrameworkCore;
using ShopApplication.DAL.Entities;
using System;
using System.Collections.Generic;

namespace ShopApplication.DAL.Context;

public partial class ShopDbDevContext : DbContext
{
    public ShopDbDevContext()
    {
    }

    public ShopDbDevContext(DbContextOptions<ShopDbDevContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<SalesOrder> SalesOrders { get; set; }

    public virtual DbSet<SalesOrderDetail> SalesOrderDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerCode);

            entity.ToTable("Customer");

            entity.HasIndex(e => e.Email, "UQ_Customer_Email").IsUnique();

            entity.HasIndex(e => e.Phone, "UQ_Customer_Phone").IsUnique();

            entity.Property(e => e.CustomerCode).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Customer_CreatedAt");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Active", "DF_Customer_Status");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Customer_UpdatedAt");
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.ItemCode);

            entity.ToTable("Item");

            entity.Property(e => e.ItemCode).HasMaxLength(20);
            entity.Property(e => e.Cost).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.ItemType).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Taxable).HasDefaultValue(false);
        });

        modelBuilder.Entity<SalesOrder>(entity =>
        {
            entity.HasKey(e => e.OrderNbr);

            entity.ToTable("SalesOrder");

            entity.Property(e => e.OrderNbr).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(400);
            entity.Property(e => e.CustomerCode).HasMaxLength(20);
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.OrderStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pending", "DF_SalesOrder_OrderStatus");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Unpaid", "DF_SalesOrder_PaymentStatus");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.CustomerCodeNavigation).WithMany(p => p.SalesOrders)
                .HasForeignKey(d => d.CustomerCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesOrder_Customer");
            entity.Property(e => e.TaxTotal)
                .HasColumnType("decimal(18, 4)")
                .HasDefaultValue(0);
        });

        modelBuilder.Entity<SalesOrderDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId);

            entity.HasIndex(e => new { e.OrderNbr, e.DetailId }, "UQ_SalesOrderDetails_Order_Line").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.ItemCode).HasMaxLength(20);
            entity.Property(e => e.OrderNbr).HasMaxLength(20);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.ItemCodeNavigation).WithMany(p => p.SalesOrderDetails)
                .HasForeignKey(d => d.ItemCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesOrderDetails_Item");

            entity.HasOne(d => d.OrderNbrNavigation).WithMany(p => p.SalesOrderDetails)
                .HasForeignKey(d => d.OrderNbr)
                .HasConstraintName("FK_SalesOrderDetails_SalesOrder");

            entity.Property(e => e.Taxable).HasDefaultValue(false);

            entity.Property(e => e.TaxRate)
                .HasColumnType("decimal(18,4)")
                .HasDefaultValue(0);

            entity.Property(e => e.TaxAmount)
                .HasColumnType("decimal(18,4)")
                .HasDefaultValue(0);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
