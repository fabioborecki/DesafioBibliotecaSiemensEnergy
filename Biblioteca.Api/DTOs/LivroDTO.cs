namespace Biblioteca.Api.DTOs;

public record LivroRequest(string Titulo, int AutorId, int GeneroId);

public record LivroResponse(int Id, string Titulo, string AutorNome, string GeneroNome);
