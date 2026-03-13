using Biblioteca.Api.Models;
using Biblioteca.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Services;

public interface IGeneroService
{
    Task<Genero> AdicionarAsync(Genero genero);
    Task<IEnumerable<Genero>> ListarTodosAsync();
}

public class GeneroService : IGeneroService
{
    private readonly BibliotecaContext _context;
    public GeneroService(BibliotecaContext context) => _context = context;

    public async Task<Genero> AdicionarAsync(Genero genero)
    {
        if (string.IsNullOrWhiteSpace(genero.Nome))
            throw new ArgumentException("O nome do gênero é obrigatório.");

        _context.Generos.Add(genero);
        await _context.SaveChangesAsync();
        return genero;
    }

    public async Task<IEnumerable<Genero>> ListarTodosAsync() => 
        await _context.Generos.ToListAsync();
}
