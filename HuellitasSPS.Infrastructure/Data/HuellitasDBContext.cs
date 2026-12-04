using HuellitasSPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HuellitasSPS.Infrastructure.Data;

public class HuellitasDbContext : DbContext
{
	public HuellitasDbContext(DbContextOptions<HuellitasDbContext> options) : base(options)
	{
	}

	public DbSet<Especie> Especies => Set<Especie>();
	public DbSet<Mascota> Mascotas => Set<Mascota>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Especie>(entity =>
		{
			entity.ToTable("Especies");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Nombre).HasMaxLength(80).IsRequired();

			entity.HasData(
				new Especie { Id = 1, Nombre = "Perro" },
				new Especie { Id = 2, Nombre = "Gato" },
				new Especie { Id = 3, Nombre = "Otro" }
			);
		});

		modelBuilder.Entity<Mascota>(entity =>
		{
			entity.ToTable("Mascotas");
			entity.HasKey(m => m.Id);
			entity.Property(m => m.Nombre).HasMaxLength(100).IsRequired();
			entity.Property(m => m.Raza).HasMaxLength(100).IsRequired();
			entity.Property(m => m.Sexo).HasMaxLength(20).IsRequired();
			entity.Property(m => m.Tamano).HasMaxLength(30).IsRequired();
			entity.Property(m => m.Historia).HasMaxLength(1000).IsRequired();
			entity.Property(m => m.Estado).HasMaxLength(30).IsRequired();

			entity.HasOne(m => m.Especie)
				  .WithMany(e => e.Mascotas)
				  .HasForeignKey(m => m.EspecieId)
				  .OnDelete(DeleteBehavior.Restrict);
		});
	}
}
