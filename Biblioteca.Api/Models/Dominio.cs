namespace Biblioteca.Api.Models;

public class Genero {
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}

public class Autor {
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}

public class Livro {
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int GeneroId { get; set; }
    public int AutorId { get; set; }
    public Genero? Genero { get; set; }
    public Autor? Autor { get; set; }
}
