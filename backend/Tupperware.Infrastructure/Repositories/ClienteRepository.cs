using Microsoft.EntityFrameworkCore;
using Tupperware.Application.DTOs;
using Tupperware.Application.Interfaces;
using Tupperware.Domain.Entities;
using Tupperware.Infrastructure.Data;


namespace Tupperware.Application.Services;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> Listar()
    {
        return await _context.Set<Cliente>().ToListAsync();
    }

    public async Task<Cliente> Criar(Cliente cliente)
    {
        _context.Set<Cliente>().Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

}