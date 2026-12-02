using Microsoft.EntityFrameworkCore;
using SutDefteri.Models;

namespace SutDefteri.Data;

public class UygulamaDbContext : DbContext
{
    public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
    {
    }

    public DbSet<Rol> Roller => Set<Rol>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
    public DbSet<SutKayit> SutKayitlari => Set<SutKayit>();
    public DbSet<AsiTuru> AsiTurleri => Set<AsiTuru>();
    public DbSet<AsiKayit> AsiKayitlari => Set<AsiKayit>();
    public DbSet<GelirGiderKategori> GelirGiderKategorileri => Set<GelirGiderKategori>();
    public DbSet<GelirGiderKayit> GelirGiderKayitlari => Set<GelirGiderKayit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rol>(e =>
        {
            e.ToTable("roller");
            e.HasKey(x => x.RolId);
            e.Property(x => x.RolId).HasColumnName("rol_id").UseIdentityAlwaysColumn();
            e.Property(x => x.RolAdi).HasColumnName("rol_adi").HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Kullanici>(e =>
        {
            e.ToTable("kullanicilar");
            e.HasKey(x => x.KullaniciId);
            e.Property(x => x.KullaniciId).HasColumnName("kullanici_id").UseIdentityAlwaysColumn();
            e.Property(x => x.RolId).HasColumnName("rol_id");
            e.Property(x => x.KullaniciAdi).HasColumnName("kullanici_adi").HasMaxLength(50).IsRequired();
            e.Property(x => x.SifreHash).HasColumnName("sifre_hash").HasMaxLength(255).IsRequired();
            e.HasOne(x => x.Rol).WithMany(r => r.Kullanicilar).HasForeignKey(x => x.RolId);
        });

        modelBuilder.Entity<Hayvan>(e =>
        {
            e.ToTable("hayvanlar");
            e.HasKey(x => x.HayvanId);
            e.Property(x => x.HayvanId).HasColumnName("hayvan_id").UseIdentityAlwaysColumn();
            e.Property(x => x.KupeNo).HasColumnName("kupe_no").HasMaxLength(20).IsRequired();
            e.Property(x => x.HayvanAdi).HasColumnName("hayvan_adi").HasMaxLength(50);
            e.Property(x => x.Cins).HasColumnName("cins").HasMaxLength(50);
            e.Property(x => x.DogumTarihi).HasColumnName("dogum_tarihi");
        });

        modelBuilder.Entity<SutKayit>(e =>
        {
            e.ToTable("sut_kayitlari");
            e.HasKey(x => x.SutKayitId);
            e.Property(x => x.SutKayitId).HasColumnName("sut_kayit_id").UseIdentityAlwaysColumn();
            e.Property(x => x.HayvanId).HasColumnName("hayvan_id");
            e.Property(x => x.Tarih).HasColumnName("tarih");
            e.Property(x => x.Litre).HasColumnName("litre").HasPrecision(8, 2);
            e.HasOne(x => x.Hayvan).WithMany(h => h.SutKayitlari).HasForeignKey(x => x.HayvanId);
        });

        modelBuilder.Entity<AsiTuru>(e =>
        {
            e.ToTable("asi_turleri");
            e.HasKey(x => x.AsiTurId);
            e.Property(x => x.AsiTurId).HasColumnName("asi_tur_id").UseIdentityAlwaysColumn();
            e.Property(x => x.AsiAdi).HasColumnName("asi_adi").HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<AsiKayit>(e =>
        {
            e.ToTable("asi_kayitlari");
            e.HasKey(x => x.AsiKayitId);
            e.Property(x => x.AsiKayitId).HasColumnName("asi_kayit_id").UseIdentityAlwaysColumn();
            e.Property(x => x.HayvanId).HasColumnName("hayvan_id");
            e.Property(x => x.AsiTurId).HasColumnName("asi_tur_id");
            e.Property(x => x.AsiTarihi).HasColumnName("asi_tarihi");
            e.Property(x => x.SonrakiAsiTarihi).HasColumnName("sonraki_asi_tarihi");
            e.HasOne(x => x.Hayvan).WithMany(h => h.AsiKayitlari).HasForeignKey(x => x.HayvanId);
            e.HasOne(x => x.AsiTuru).WithMany(t => t.AsiKayitlari).HasForeignKey(x => x.AsiTurId);
        });

        modelBuilder.Entity<GelirGiderKategori>(e =>
        {
            e.ToTable("gelir_gider_kategorileri");
            e.HasKey(x => x.KategoriId);
            e.Property(x => x.KategoriId).HasColumnName("kategori_id").UseIdentityAlwaysColumn();
            e.Property(x => x.KategoriAdi).HasColumnName("kategori_adi").HasMaxLength(100).IsRequired();
            e.Property(x => x.IslemTuru).HasColumnName("islem_turu").HasMaxLength(10).IsRequired();
        });

        modelBuilder.Entity<GelirGiderKayit>(e =>
        {
            e.ToTable("gelir_gider_kayitlari");
            e.HasKey(x => x.KayitId);
            e.Property(x => x.KayitId).HasColumnName("kayit_id").UseIdentityAlwaysColumn();
            e.Property(x => x.KategoriId).HasColumnName("kategori_id");
            e.Property(x => x.Tarih).HasColumnName("tarih");
            e.Property(x => x.Tutar).HasColumnName("tutar").HasPrecision(12, 2);
            e.Property(x => x.Aciklama).HasColumnName("aciklama").HasMaxLength(255);
            e.HasOne(x => x.Kategori).WithMany(k => k.Kayitlar).HasForeignKey(x => x.KategoriId);
        });
    }
}
