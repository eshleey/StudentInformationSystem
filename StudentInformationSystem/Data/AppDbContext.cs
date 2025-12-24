using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Fakulte> Fakulteler => Set<Fakulte>();
        public DbSet<Bolum> Bolumler => Set<Bolum>();
        public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
        public DbSet<Ders> Dersler => Set<Ders>();
        public DbSet<OgrenciDers> OgrenciDersler => Set<OgrenciDers>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fakulte>(e => 
            {
                e.ToTable("tFakulte", "dbo");
                e.HasKey(x => x.FakulteID).HasName("PK_tFakulte");
                e.Property(x => x.FakulteID).HasColumnName("fakulteID").ValueGeneratedOnAdd();
                e.Property(x => x.FakulteAd).HasColumnName("fakulteAd").HasMaxLength(100).IsRequired();

                e.HasIndex(x => x.FakulteAd).IsUnique().HasDatabaseName("UQ_tFakulte_fakulteAd");
                e.ToTable(t => t.HasCheckConstraint("CK_tFakulte_fakulteAd", "LEN(LTRIM(RTRIM(fakulteAd))) > 0"));
            });

            modelBuilder.Entity<Bolum>(e =>
            {
                e.ToTable("tBolum", "dbo");
                e.HasKey(x => x.BolumID).HasName("PK_tBolum");
                e.Property(x => x.BolumID).HasColumnName("bolumID").ValueGeneratedOnAdd();
                e.Property(x => x.BolumAd).HasColumnName("bolumAd").HasMaxLength(100).IsRequired();
                e.Property(x => x.FakulteID).HasColumnName("fakulteID").IsRequired();

                e.HasOne(x => x.Fakulte)
                    .WithMany(x => x.Bolumler)
                    .HasForeignKey(x => x.FakulteID)
                    .HasConstraintName("FK_tBolum_tFakulte")
                    .OnDelete(DeleteBehavior.NoAction);

                e.HasIndex(x => new { x.FakulteID, x.BolumAd }).IsUnique().HasDatabaseName("UQ_tBolum_fakulteID_bolumAd");
                e.ToTable(t => t.HasCheckConstraint("CK_tBolum_bolumAd", "LEN(LTRIM(RTRIM(bolumAd))) > 0"));
            });

            modelBuilder.Entity<Ogrenci>(e =>
            {
                e.ToTable("tOgrenci", "dbo");
                e.HasKey(x => x.OgrenciID).HasName("PK_tOgrenci");

                e.Property(x => x.OgrenciID).HasColumnName("ogrenciID").ValueGeneratedNever();
                e.Property(x => x.Ad).HasColumnName("ad").HasMaxLength(50).IsRequired();
                e.Property(x => x.Soyad).HasColumnName("soyad").HasMaxLength(50).IsRequired();
                e.Property(x => x.BolumID).HasColumnName("bolumID").IsRequired();

                e.HasOne(x => x.Bolum)
                    .WithMany(x => x.Ogrenciler)
                    .HasForeignKey(x => x.BolumID)
                    .HasConstraintName("FK_tOgrenci_tBolum")
                    .OnDelete(DeleteBehavior.NoAction);

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_tOgrenci_ogrenciID", "ogrenciID > 0");
                    t.HasCheckConstraint("CK_tOgrenci_ad", "LEN(LTRIM(RTRIM(ad))) > 0");
                    t.HasCheckConstraint("CK_tOgrenci_soyad", "LEN(LTRIM(RTRIM(soyad))) > 0");
                });
            });

            modelBuilder.Entity<Ders>(e =>
            {
                e.ToTable("tDers", "dbo");
                e.HasKey(x => x.DersID).HasName("PK_tDers");

                e.Property(x => x.DersID).HasColumnName("dersID").ValueGeneratedOnAdd();
                e.Property(x => x.DersAd).HasColumnName("dersAd").HasMaxLength(120).IsRequired();
                e.Property(x => x.BolumID).HasColumnName("bolumID").IsRequired();

                e.HasOne(x => x.Bolum).WithMany(b => b.Dersler).HasForeignKey(x => x.BolumID).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_tDers_tBolum");

                e.HasIndex(x => new { x.BolumID, x.DersAd }).IsUnique().HasDatabaseName("UQ_tDers_bolumID_dersAd");
                e.ToTable(t => t.HasCheckConstraint("CK_tDers_dersAd", "LEN(LTRIM(RTRIM(dersAd))) > 0"));
            });

            modelBuilder.Entity<OgrenciDers>(e =>
            {
                e.ToTable("tOgrenciDers", "dbo");

                e.HasKey(x => new { x.OgrenciID, x.DersID, x.Yil, x.Yariyil })
                 .HasName("PK_tOgrenciDers");

                e.Property(x => x.OgrenciID).HasColumnName("ogrenciID");
                e.Property(x => x.DersID).HasColumnName("dersID");
                e.Property(x => x.Yil).HasColumnName("yil").HasColumnType("smallint");
                e.Property(x => x.Yariyil).HasColumnName("yariyil").HasColumnType("tinyint");
                e.Property(x => x.Vize).HasColumnName("vize").HasColumnType("tinyint").IsRequired(false);
                e.Property(x => x.Final).HasColumnName("final").HasColumnType("tinyint").IsRequired(false);

                e.HasOne(x => x.Ogrenci)
                    .WithMany(x => x.OgrenciDersler)
                    .HasForeignKey(x => x.OgrenciID)
                    .HasConstraintName("FK_tOgrenciDers_tOgrenci")
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Ders)
                    .WithMany(x => x.OgrenciDersler)
                    .HasForeignKey(x => x.DersID)
                    .HasConstraintName("FK_tOgrenciDers_tDers")
                    .OnDelete(DeleteBehavior.Cascade);

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_tOgrenciDers_yil", "yil BETWEEN 2000 AND 2100");
                    t.HasCheckConstraint("CK_tOgrenciDers_yariyil", "yariyil IN (1,2)");
                    t.HasCheckConstraint("CK_tOgrenciDers_vize", "vize IS NULL OR vize BETWEEN 0 AND 100");
                    t.HasCheckConstraint("CK_tOgrenciDers_final", "final IS NULL OR final BETWEEN 0 AND 100");
                });

                e.HasIndex(x => new { x.DersID, x.Yil, x.Yariyil })
                    .HasDatabaseName("IX_tOgrenciDers_ders_yil_yariyil");
            });
        }
    }
}
