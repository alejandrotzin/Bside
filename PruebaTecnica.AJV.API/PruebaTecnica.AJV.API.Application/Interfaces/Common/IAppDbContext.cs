using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PruebaTecnica.AJV.API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.AJV.API.Application.Interfaces.Common
{
    public interface IAppDbContext
    {
        DbSet<Area> Areas { get; }
        DbSet<Empleado> Empleados { get; }
        Task<int>SaveChangesAsync(CancellationToken cancellationToken = default);
        EntityEntry Remove(object entity);
    }
}
