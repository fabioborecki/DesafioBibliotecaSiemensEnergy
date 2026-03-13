using Biblioteca.Api.Models;
using Biblioteca.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly ILivroService _livroService;

    public LivrosController(ILivroService livroService)
    {
        _livroService = livroService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var livros = await _livroService.ListarTodosAsync();
        return Ok(livros);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Livro livro)
    {
        try 
        {
            var novoLivro = await _livroService.AdicionarLivroAsync(livro);
            return CreatedAtAction(nameof(Get), new { id = novoLivro.Id }, novoLivro);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
