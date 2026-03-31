using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Backend_Kasir.Database;

public partial class KasirContext : DbContext
{
    public KasirContext()
    {
    }

    public KasirContext(DbContextOptions<KasirContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DetailPenjualan> DetailPenjualans { get; set; }

    public virtual DbSet<Kategory> Kategories { get; set; }

    public virtual DbSet<Pelanggan> Pelanggans { get; set; }

    public virtual DbSet<Penjualan> Penjualans { get; set; }

    public virtual DbSet<Produk> Produks { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LENOVO_LAPTOP\\SQLEXPRESS;Initial Catalog=Kasir;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetailPenjualan>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__DetailPe__135C314DD3026A2A");

            entity.ToTable("DetailPenjualan");

            entity.HasIndex(e => e.PenjualanId, "IX_DetailPenjualan_PenjualanID");

            entity.HasIndex(e => e.ProdukId, "IX_DetailPenjualan_ProdukID");

            entity.Property(e => e.DetailId).HasColumnName("DetailID");
            entity.Property(e => e.PenjualanId).HasColumnName("PenjualanID");
            entity.Property(e => e.ProdukId).HasColumnName("ProdukID");

            entity.HasOne(d => d.Penjualan).WithMany(p => p.DetailPenjualans)
                .HasForeignKey(d => d.PenjualanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetailPen__Penju__45F365D3");

            entity.HasOne(d => d.Produk).WithMany(p => p.DetailPenjualans)
                .HasForeignKey(d => d.ProdukId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetailPen__Produ__46E78A0C");
        });

        modelBuilder.Entity<Kategory>(entity =>
        {
            entity.ToTable("Kategory");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.NamaKategori)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Pelanggan>(entity =>
        {
            entity.HasKey(e => e.PelangganId).HasName("PK__Pelangga__F4070F954E632F16");

            entity.ToTable("Pelanggan");

            entity.Property(e => e.PelangganId).HasColumnName("PelangganID");
            entity.Property(e => e.Alamat).IsUnicode(false);
            entity.Property(e => e.NamaPelanggan)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomorTelepon)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Penjualan>(entity =>
        {
            entity.HasKey(e => e.PenjualanId).HasName("PK__Penjuala__A7B26106D53D262C");

            entity.ToTable("Penjualan");

            entity.HasIndex(e => e.PelangganId, "IX_Penjualan_PelangganID");

            entity.HasIndex(e => e.UserId, "IX_Penjualan_UserID");

            entity.Property(e => e.PenjualanId).HasColumnName("PenjualanID");
            entity.Property(e => e.PelangganId).HasColumnName("PelangganID");
            entity.Property(e => e.TanggalPenjualan).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Pelanggan).WithMany(p => p.Penjualans)
                .HasForeignKey(d => d.PelangganId)
                .HasConstraintName("FK__Penjualan__Pelan__4222D4EF");

            entity.HasOne(d => d.User).WithMany(p => p.Penjualans)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Penjualan__UserI__4316F928");
        });

        modelBuilder.Entity<Produk>(entity =>
        {
            entity.HasKey(e => e.ProdukId).HasName("PK__Produk__07285E1C09C95FBD");

            entity.ToTable("Produk");

            entity.HasIndex(e => e.KategoriId, "IX_Produk_KategoriID");

            entity.Property(e => e.ProdukId).HasColumnName("ProdukID");
            entity.Property(e => e.Foto).IsUnicode(false);
            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.NamaProduk)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Kategori).WithMany(p => p.Produks)
                .HasForeignKey(d => d.KategoriId)
                .HasConstraintName("FK_Produk_Kategory");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Role__8AFACE3AE3E7D5E3");

            entity.ToTable("Role");

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.NamaRole)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CCAC90AE3E8E");

            entity.ToTable("User");

            entity.HasIndex(e => e.RoleId, "IX_User_RoleID");

            entity.HasIndex(e => e.Username, "UQ__User__536C85E40A12C705").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__User__A9D10534889DC7B6").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NamaLengkap)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NoHp)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User__RoleID__3B75D760");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
