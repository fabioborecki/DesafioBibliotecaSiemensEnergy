using Biblioteca.Api.Models;
using Biblioteca.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Services;

public interface IAutorService
{
    Task<Autor> AdicionarAsync(Autor autor);
    Task<IEnumerable<Autor>> ListarTodosAsync();
}

public class AutorService : IAutorService
{
    private readonly BibliotecaContext _context;
    public AutorService(BibliotecaContext context) => _context = context;

    public async Task<Autor> AdicionarAsync(Autor autor)
    {
        if (string.IsNullOrWhiteSpace(autor.Nome))
            throw new ArgumentException("O nome do autor é obrigatório.");

        _context.Autores.Add(autor);
        await _context.SaveChangesAsync();
        return autor;
    }

    public async Task<IEnumerable<Autor>> ListarTodosAsync() => 
        await _context.Autores.ToListAsync();
}
