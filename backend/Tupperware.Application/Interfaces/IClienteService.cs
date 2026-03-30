using Tupperware.Application.DTOs;

namespace Tupperware.Application.Interfaces;

public interface IClienteService
{
    Task<List<ClienteDto>> Listar();
    Task<ClienteDto> Criar(CriarClienteDto dto);
}