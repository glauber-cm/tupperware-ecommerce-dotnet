using Microsoft.AspNetCore.Mvc;
using Tupperware.Application.DTOs;
using Tupperware.Application.Interfaces;

namespace Tupperware.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _service;

    public ClienteController(IClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        return Ok(await _service.Listar());
    }

    [HttpPost]
    public async Task<ActionResult> Criar([FromBody] CriarClienteDto dto)
    {
        return Ok(await _service.Criar(dto));
    }
}