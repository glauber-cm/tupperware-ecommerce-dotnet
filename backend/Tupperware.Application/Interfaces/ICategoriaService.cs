using Tupperware.Application.DTOs;

namespace Tupperware.Application.Interfaces;

public interface ICategoriaService
{
    Task<List<CategoriaDto>> Listar();
    Task<CategoriaDto> Criar(CriarCategoriaDto dto);
}