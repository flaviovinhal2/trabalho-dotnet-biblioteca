using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Biblioteca.Infrastructure.Mappings;

public class LivroMap : IEntityTypeConfiguration<Livro>
{
    public void Configure(EntityTypeBuilder<Livro> builder)
    {
        builder.ToTable("Livros");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(l => l.Isbn)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(l => l.Isbn)
            .IsUnique();

        builder.Property(l => l.AnoPublicacao)
            .IsRequired();

        builder.Property(l => l.QuantidadeEstoque)
            .IsRequired();

        // Chave estrangeira obrigatória para o Autor
        builder.HasOne(l => l.Autor)
            .WithMany(a => a.Livros)
            .HasForeignKey(l => l.AutorId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
