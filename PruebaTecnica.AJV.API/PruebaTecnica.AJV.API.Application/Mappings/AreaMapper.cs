using Microsoft.EntityFrameworkCore.Internal;
using PruebaTecnica.AJV.API.Application.Dtos.Area;
using PruebaTecnica.AJV.API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.AJV.API.Application.Mappings
{
    public static class AreaMapper
    {
        public static Area ToEntity(AreaCreateDto dto) => new Area { Descripcion = dto.Descripcion };
        public static void ToExistingEntity(Area entity, AreaUpdateDto dto)
        {
            entity.Id = dto.Id;
            entity.Descripcion = dto.Descripcion!;
        }
        public static AreaDto ToDto(Area entity) => new AreaDto { Id = entity.Id, Descripcion = entity.Descripcion };
        public static List<AreaDto> ToDto(IEnumerable<Area> entities) => entities.Select(ToDto).ToList();

        public static IQueryable<Area>ApplyFilter(IQueryable<Area> query, AreaFilterDto filter)
        {
            if (!string.IsNullOrEmpty(filter.Descripcion))
                query = query.Where(e => e.Descripcion.Contains(filter.Descripcion));
            if (filter.Id != null)
                query = query.Where(e => e.Id == filter.Id);

            return query;
        }
    }
}
