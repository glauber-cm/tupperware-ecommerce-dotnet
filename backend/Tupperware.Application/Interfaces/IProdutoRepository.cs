using Tupperware.Domain.Entities;

namespace Tupperware.Application.Interfaces;

public interface IProdutoRepository
{
    Task<List<Produto>> Listar();
    Task<Produto> Criar(Produto produto);
}