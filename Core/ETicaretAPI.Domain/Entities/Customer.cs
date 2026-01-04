using System;
using ETicaretAPI.Domain.Common;

namespace ETicaretAPI.Domain.Entities;

public class Customer : BaseEntity
{
    public string? Name { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
