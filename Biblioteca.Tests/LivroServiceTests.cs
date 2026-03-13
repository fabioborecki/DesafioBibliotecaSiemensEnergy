using Xunit;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Api.Data;
using Biblioteca.Api.Models;
using Biblioteca.Api.Services;
using FluentAssertions;

namespace Biblioteca.Tests;

public class LivroServiceTests
{
    private BibliotecaContext GetDatabase()
    {
        var options = new DbContextOptionsBuilder<BibliotecaContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new BibliotecaContext(options);
    }

    // teste de livros ---
    [Fact]
    public async Task AdicionarLivro_DeveLancarExcecao_QuandoTituloForVazio()
    {
        var context = GetDatabase();
        var service = new LivroService(context);
        var livro = new Livro { Titulo = "", AutorId = 1, GeneroId = 1 };

        Func<Task> act = async () => await service.AdicionarLivroAsync(livro);

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("O título do livro não pode estar vazio.");
    }

    // --- teste de autores---
    [Fact]
    public async Task AdicionarAutor_DeveLancarExcecao_QuandoNomeForVazio()
    {
        var context = GetDatabase();
        var service = new AutorService(context);
        var autor = new Autor { Nome = "" };

        Func<Task> act = async () => await service.AdicionarAsync(autor);

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("O nome do autor é obrigatório.");
    }

    [Fact]
    public async Task AdicionarAutor_DeveSalvarCorretamente_QuandoDadosValidos()
    {
        var context = GetDatabase();
        var service = new AutorService(context);
        var autor = new Autor { Nome = "Machado de Assis" };

        await service.AdicionarAsync(autor);

        context.Autores.Count().Should().Be(1);
        var salvo = await context.Autores.FirstAsync();
        salvo.Nome.Should().Be("Machado de Assis");
    }

    // --- teste de generos---
    [Fact]
    public async Task AdicionarGenero_DeveLancarExcecao_QuandoNomeForVazio()
    {
        var context = GetDatabase();
        var service = new GeneroService(context);
        var genero = new Genero { Nome = "" };

        Func<Task> act = async () => await service.AdicionarAsync(genero);

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("O nome do gênero é obrigatório.");
    }

    [Fact]
    public async Task AdicionarGenero_DeveSalvarCorretamente_QuandoDadosValidos()
    {
        var context = GetDatabase();
        var service = new GeneroService(context);
        var genero = new Genero { Nome = "Terror" };

        await service.AdicionarAsync(genero);

        context.Generos.Count().Should().Be(1);
        var salvo = await context.Generos.FirstAsync();
        salvo.Nome.Should().Be("Terror");
    }
}
