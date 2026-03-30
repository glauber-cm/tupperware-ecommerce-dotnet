using Tupperware.Application.DTOs;
using Tupperware.Application.Interfaces;
using Tupperware.Domain.Entities;

namespace Tupperware.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClienteDto>> Listar()
    {
        var clientes = await _repository.Listar();

        return clientes.Select(c => new ClienteDto
        {
            Id = c.Id,
            Nome = c.Nome,
            Email = c.Email
        }).ToList();
    }

    public async Task<ClienteDto> Criar(CriarClienteDto dto)
    {
        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Email = dto.Email
        };

        var criado = await _repository.Criar(cliente);

        return new ClienteDto
        {
            Id = criado.Id,
            Nome = criado.Nome,
            Email = criado.Email
        };
    }
}