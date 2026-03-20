using Tupperware.Application.DTOs;

namespace Tupperware.Application.Interfaces;

public interface IProdutoService
{
    Task<List<ProdutoDto>> Listar();
    Task<ProdutoDto> Criar(CriarProdutoDto dto);
}