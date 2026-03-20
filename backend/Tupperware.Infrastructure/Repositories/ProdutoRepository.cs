using Microsoft.EntityFrameworkCore;
using Tupperware.Domain.Entities;
using Tupperware.Infrastructure.Data;
using Tupperware.Application.Interfaces;

namespace Tupperware.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Produto>> Listar()
    {
        return await _context.Produtos.ToListAsync();
    }

    public async Task<Produto> Criar(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

}