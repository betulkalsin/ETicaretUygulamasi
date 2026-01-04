using System;
using System.Diagnostics.Contracts;
using ETicaretAPI.Domain.Common;

namespace ETicaretAPI.Domain.Entities;

public class Product : BaseEntity
{
public string? Name { get; set; }
public int Stock { get; set; }
public long Price { get; set; }
public ICollection<Order> Orders { get; set; }= new List<Order>();
}
