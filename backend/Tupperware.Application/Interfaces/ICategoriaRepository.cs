using Tupperware.Domain.Entities;

namespace Tupperware.Application.Interfaces;

public interface ICategoriaRepository
{
    Task<List<Categoria>> Listar();
    Task<Categoria> Criar(Categoria categoria);
}