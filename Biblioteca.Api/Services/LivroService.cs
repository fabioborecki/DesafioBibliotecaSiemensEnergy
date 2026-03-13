using Biblioteca.Api.Models;
using Biblioteca.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Services;

public interface ILivroService
{
    Task<Livro> AdicionarLivroAsync(Livro livro);
    Task<IEnumerable<Livro>> ListarTodosAsync();
}

public class LivroService : ILivroService
{
    private readonly BibliotecaContext _context;

    public LivroService(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<Livro> AdicionarLivroAsync(Livro livro)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
            throw new ArgumentException("O título do livro não pode estar vazio.");

        if (livro.AutorId <= 0 || livro.GeneroId <= 0)
            throw new ArgumentException("Autor e Gênero válidos são obrigatórios.");

        _context.Livros.Add(livro);
        await _context.SaveChangesAsync();
        
        return livro;
    }

    public async Task<IEnumerable<Livro>> ListarTodosAsync()
    {
        return await _context.Livros
            .Include(l => l.Autor)
            .Include(l => l.Genero)
            .ToListAsync();
    }
}
