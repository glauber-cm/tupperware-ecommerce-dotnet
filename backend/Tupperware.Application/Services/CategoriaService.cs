using System.Runtime.CompilerServices;
using Tupperware.Application.DTOs;
using Tupperware.Application.Interfaces;
using Tupperware.Domain.Entities;

namespace Tupperware.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoriaDto>> Listar()
    {
        var categorias = await _repository.Listar();

        return categorias.Select(c => new CategoriaDto
        {
            Id = c.Id,
            Nome = c.Nome
        }).ToList();
    }

    public async Task<CategoriaDto> Criar(CriarCategoriaDto dto)
    {
        var categoria = new Categoria
        {
            Nome = dto.Nome
        };

        var criada = await _repository.Criar(categoria);

        return new CategoriaDto
        {
            Id = criada.Id,
            Nome = criada.Nome
        };
    }
}