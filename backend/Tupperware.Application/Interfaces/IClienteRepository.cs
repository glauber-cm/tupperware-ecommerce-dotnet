using Tupperware.Domain.Entities;

namespace Tupperware.Application.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> Listar();
    Task<Cliente> Criar(Cliente cliente);
}