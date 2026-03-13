using Microsoft.AspNetCore.Mvc;
using Biblioteca.Api.Models;
using Biblioteca.Api.Services;

namespace Biblioteca.Api.Controllers;

[ApiController]
[Route("v1/[controller]")]
public class AutoresController : ControllerBase
{
    private readonly IAutorService _autorService;
    public AutoresController(IAutorService autorService) => _autorService = autorService;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _autorService.ListarTodosAsync());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Autor autor)
    {
        try 
        {
            return Ok(await _autorService.AdicionarAsync(autor));
        }
        catch (ArgumentException ex) 
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
