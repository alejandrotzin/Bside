using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.AJV.API.Infrastructure.Persistance
{
    public static class DependencyInyection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<PruebaTecnicaAJVDbContext>(opts => opts.UseSqlServer(connectionString));

            //aquí registro de repos

            return services;
        }
    }
}
