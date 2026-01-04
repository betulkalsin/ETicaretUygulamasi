using System;
using ETicaretAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ETicaretApi.Persistence.Contexts;

public class ETicaretApiDbContext : DbContext
{
    public ETicaretApiDbContext(DbContextOptions option) : base(option) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Customer>Customers{ get; set;}
}
