using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace kursovaya_SMPP.Models;

public partial class KursovayaSmppContext : DbContext
{
    public KursovayaSmppContext()
    {
    }

    public KursovayaSmppContext(DbContextOptions<KursovayaSmppContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<AdminsStatus> AdminsStatuses { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrdersHistory> OrdersHistories { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Specification> Specifications { get; set; }

    public virtual DbSet<Stock> Stocks { get; set; }

    public virtual DbSet<TypesProduct> TypesProducts { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-8VFOGQA\\SQLEXPRESS;Initial Catalog=kursovaya_SMPP;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.IdAdmin).HasName("PK__admins__89472E95E2C4D391");

            entity.ToTable("admins");

            entity.HasIndex(e => e.EmailAdmin, "unique_email_admin").IsUnique();

            entity.HasIndex(e => e.LoginAdmin, "unique_login_admin").IsUnique();

            entity.Property(e => e.IdAdmin).HasColumnName("id_admin");
            entity.Property(e => e.EmailAdmin)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_admin");
            entity.Property(e => e.FirstnameAdmin)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("firstname_admin");
            entity.Property(e => e.LastnameAdmin)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("lastname_admin");
            entity.Property(e => e.LoginAdmin)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("login_admin");
            entity.Property(e => e.PasswordAdmin)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password_admin");
        });

        modelBuilder.Entity<AdminsStatus>(entity =>
        {
            entity.HasKey(e => e.IdStatus).HasName("PK__admins_s__5D2DC6E8DD794E0D");

            entity.ToTable("admins_status");

            entity.HasIndex(e => e.IdAdminStatus, "UQ__admins_s__F5F80A7D55275B2D").IsUnique();

            entity.Property(e => e.IdStatus).HasColumnName("id_status");
            entity.Property(e => e.IdAdminStatus).HasColumnName("id_admin_status");
            entity.Property(e => e.LastActivity)
                .HasColumnType("datetime")
                .HasColumnName("last_activity");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status");

            entity.HasOne(d => d.IdAdminStatusNavigation).WithOne(p => p.AdminsStatus)
                .HasForeignKey<AdminsStatus>(d => d.IdAdminStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__admins_st__id_ad__03F0984C");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrder).HasName("PK__orders__DD5B8F3F8059912E");

            entity.ToTable("orders");

            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.AmountProducts).HasColumnName("amount_products");
            entity.Property(e => e.DateEndOrder).HasColumnName("date_end_order");
            entity.Property(e => e.DateStartOrder).HasColumnName("date_start_order");
            entity.Property(e => e.IdProduct).HasColumnName("id_product");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.StatusOrder)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("status_order");
            entity.Property(e => e.UserAdress)
                .HasMaxLength(90)
                .HasColumnName("user_adress");

            entity.HasOne(d => d.IdProductNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders__id_produ__5070F446");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders__id_user__52593CB8");
        });

        modelBuilder.Entity<OrdersHistory>(entity =>
        {
            entity.HasKey(e => e.IdOrderHis).HasName("PK__orders_h__402D8C1E14A8FF2B");

            entity.ToTable("orders_history");

            entity.HasIndex(e => e.IdOrderOrder, "unique_order_history").IsUnique();

            entity.Property(e => e.IdOrderHis).HasColumnName("id_order_his");
            entity.Property(e => e.AdminHistory).HasColumnName("admin_history");
            entity.Property(e => e.IdOrderOrder).HasColumnName("id_order_order");

            entity.HasOne(d => d.AdminHistoryNavigation).WithMany(p => p.OrdersHistories)
                .HasForeignKey(d => d.AdminHistory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders_hi__admin__60A75C0F");

            entity.HasOne(d => d.IdOrderOrderNavigation).WithOne(p => p.OrdersHistory)
                .HasForeignKey<OrdersHistory>(d => d.IdOrderOrder)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders_hi__id_or__5FB337D6");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProduct).HasName("PK__products__BA39E84F6ED682DC");

            entity.ToTable("products");

            entity.Property(e => e.IdProduct).HasColumnName("id_product");
            entity.Property(e => e.IdTypeProduct).HasColumnName("id_type_product");
            entity.Property(e => e.NameProduct)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name_product");

            entity.HasOne(d => d.IdTypeProductNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdTypeProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__products__id_typ__4D94879B");
        });

        modelBuilder.Entity<Specification>(entity =>
        {
            entity.HasKey(e => e.IdSpecification).HasName("PK__specific__9AA1849C87DE5C96");

            entity.ToTable("specifications");

            entity.Property(e => e.IdSpecification).HasColumnName("id_specification");
            entity.Property(e => e.IdProduct).HasColumnName("id_product");
            entity.Property(e => e.SpecificationName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("specification_name");
            entity.Property(e => e.SpecificationValue)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("specification_value");

            entity.HasOne(d => d.IdProductNavigation).WithMany(p => p.Specifications)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__specifica__id_pr__5535A963");
        });

        modelBuilder.Entity<Stock>(entity =>
        {
            entity.HasKey(e => e.IdStock).HasName("PK__stock__3A39590A9EB59966");

            entity.ToTable("stock");

            entity.Property(e => e.IdStock).HasColumnName("id_stock");
            entity.Property(e => e.IdProduct).HasColumnName("id_product");
            entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.IdProductNavigation).WithMany(p => p.Stocks)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__stock__id_produc__59FA5E80");

            entity.HasOne(d => d.IdWarehouseNavigation).WithMany(p => p.Stocks)
                .HasForeignKey(d => d.IdWarehouse)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__stock__id_wareho__5AEE82B9");
        });

        modelBuilder.Entity<TypesProduct>(entity =>
        {
            entity.HasKey(e => e.IdTypeProduct).HasName("PK__types_pr__24D6169AE9591E3A");

            entity.ToTable("types_products");

            entity.Property(e => e.IdTypeProduct).HasColumnName("id_type_product");
            entity.Property(e => e.NameTypeProduct)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name_type_product");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PK__users__D2D1463786809FC5");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "unique_email").IsUnique();

            entity.HasIndex(e => e.LoginUser, "unique_login_user").IsUnique();

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Firstname)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("firstname");
            entity.Property(e => e.Lastname)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("lastname");
            entity.Property(e => e.LoginUser)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("login_user");
            entity.Property(e => e.PasswordUser)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password_user");
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.IdWarehouse).HasName("PK__warehous__BBAE61067F0A1355");

            entity.ToTable("warehouses");

            entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.NameWarehouse)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("name_warehouse");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
