using Microsoft.AspNetCore.Mvc;
using Tupperware.Application.DTOs;
using Tupperware.Application.Interfaces;

namespace Tupperware.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        return Ok(await _service.Listar());
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarCategoriaDto dto)
    {
        return Ok(await _service.Criar(dto));
    }
}
    