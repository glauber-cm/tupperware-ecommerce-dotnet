using Microsoft.EntityFrameworkCore;
using Tupperware.Domain.Entities;
using Tupperware.Infrastructure.Data;
using Tupperware.Application.Interfaces;

namespace Tupperware.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> Listar()
    {
        return await _context.Set<Categoria>().ToListAsync();
    }

    public async Task<Categoria> Criar(Categoria categoria)
    {
        _context.Set<Categoria>().Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    } 
}