using Microsoft.AspNetCore.Mvc;
using Biblioteca.Api.Models;
using Biblioteca.Api.Services;

namespace Biblioteca.Api.Controllers;

[ApiController]
[Route("v1/[controller]")]
public class GenerosController : ControllerBase
{
    private readonly IGeneroService _generoService;
    public GenerosController(IGeneroService generoService) => _generoService = generoService;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _generoService.ListarTodosAsync());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Genero genero)
    {
        try 
        {
            return Ok(await _generoService.AdicionarAsync(genero));
        }
        catch (ArgumentException ex) 
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
