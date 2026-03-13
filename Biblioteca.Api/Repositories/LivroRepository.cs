using Biblioteca.Api.Data;
using Biblioteca.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Repositories;

public interface ILivroRepository {
    Task<IEnumerable<Livro>> ListarTodos();
    Task Adicionar(Livro livro);
}

public class LivroRepository : ILivroRepository {
    private readonly BibliotecaContext _db;
    public LivroRepository(BibliotecaContext db) => _db = db;

    public async Task<IEnumerable<Livro>> ListarTodos() => 
        await _db.Livros.Include(l => l.Autor).Include(l => l.Genero).ToListAsync();

    public async Task Adicionar(Livro livro) {
        _db.Livros.Add(livro);
        await _db.SaveChangesAsync();
    }
}
