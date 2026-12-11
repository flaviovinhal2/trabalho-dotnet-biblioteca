using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Biblioteca.Infrastructure.Mappings;

public class AutorMap : IEntityTypeConfiguration<Autor>
{
    public void Configure(EntityTypeBuilder<Autor> builder)
    {
        builder.ToTable("Autores");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Nome)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(a => a.Nacionalidade)
            .IsRequired()
            .HasMaxLength(60);

        builder.Property(a => a.DataNascimento)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(a => a.Email)
            .HasMaxLength(150);

        // Relacionamento 1:N — Autor (1) -> Livros (N)
        builder.HasMany(a => a.Livros)
            .WithOne(l => l.Autor)
            .HasForeignKey(l => l.AutorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
