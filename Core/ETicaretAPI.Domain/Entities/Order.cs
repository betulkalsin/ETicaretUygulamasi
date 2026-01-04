using System;
using ETicaretAPI.Domain.Common;

namespace ETicaretAPI.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerId{ get; set;}
    public string? Description { get; set; }
    public string? Address { get; set; }
    public ICollection<Product> Products = new List<Product>();
    public Customer Customer { get; set; } = null!;
}
