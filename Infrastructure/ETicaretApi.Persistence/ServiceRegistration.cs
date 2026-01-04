using System;
using ETicaretApi.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ETicaretApi.Persistence;

public static class ServiceRegistration
{
    public static void AddPersistenceServices(this IServiceCollection services)
    {
    services.AddDbContext<ETicaretApiDbContext>(options=> options.UseNpgsql(
    Configuration.ConnectionString));
}
}
