using Microsoft.AspNetCore.Mvc;
using Tupperware.Application.DTOs;
using Tupperware.Application.Interfaces;

namespace Tupperware.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService  _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var produtos = await _service.Listar();
        return Ok(produtos);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarProdutoDto dto)
    {
        var produto = await _service.Criar(dto);
        return Ok(produto);
    }

}