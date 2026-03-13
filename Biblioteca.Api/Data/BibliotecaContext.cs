using Microsoft.EntityFrameworkCore;
using Biblioteca.Api.Models;

namespace Biblioteca.Api.Data;

public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options) { }

    public DbSet<Livro> Livros { get; set; }
    public DbSet<Autor> Autores { get; set; }
    public DbSet<Genero> Generos { get; set; }

//pra inserir alguns valores pra não começar vazio...
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Autor>().HasData(
        new Autor { Id = 1, Nome = "Machado de Assis" },
        new Autor { Id = 2, Nome = "J.K. Rowling" },
        new Autor { Id = 3, Nome = "Paulo Coelho" }
    );

    modelBuilder.Entity<Genero>().HasData(
        new Genero { Id = 1, Nome = "Literatura Brasileira" },
        new Genero { Id = 2, Nome = "Fantasia" },
        new Genero { Id = 3, Nome = "Autoajuda" }
    );

    modelBuilder.Entity<Livro>().HasData(
        new Livro { Id = 1, Titulo = "Dom Casmurro", AutorId = 1, GeneroId = 1 },
        new Livro { Id = 2, Titulo = "Harry Potter e a Pedra Filosofal", AutorId = 2, GeneroId = 2 },
        new Livro { Id = 3, Titulo = "O Alquimista", AutorId = 3, GeneroId = 3 }
    );

    base.OnModelCreating(modelBuilder);
}
}