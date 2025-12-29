using Microsoft.EntityFrameworkCore;
using LojaAPI.Models;

namespace LojaAPI.Data;

public class LojaContext : DbContext
{
    // O Construtor aceita opções (como a string de conexão) vindas do Program.cs
    public LojaContext(DbContextOptions<LojaContext> options) : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; }
}