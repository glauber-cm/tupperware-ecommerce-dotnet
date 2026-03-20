using Tupperware.Application.DTOs;
using Tupperware.Application.Interfaces;
using Tupperware.Domain.Entities;

namespace Tupperware.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;

    public ProdutoService(IProdutoRepository  repository)
    {
        _repository = repository;
    }

    public async Task<List<ProdutoDto>> Listar()
    {
        var produtos = await _repository.Listar();

        return produtos.Select(p => new ProdutoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Preco = p.Preco,
            Estoque = p.Estoque
            
        }).ToList();
    }

    public async Task<ProdutoDto> Criar(CriarProdutoDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Preco = dto.Preco,
            Estoque = dto.Estoque
        };

            var criado = await _repository.Criar(produto);

        return new ProdutoDto
        {
            Id = criado.Id,
            Nome = criado.Nome,
            Preco = criado.Preco,
            Estoque = criado.Estoque
        };
    }
}