
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.AJV.API.Application.Dtos.Area;
using PruebaTecnica.AJV.API.Application.Interfaces;
using PruebaTecnica.AJV.API.Application.Interfaces.Common;
using PruebaTecnica.AJV.API.Application.Mappings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.AJV.API.Application.Services
{
    public class AreaService : IAreaService
    {
        protected readonly IAppDbContext _dbContext;
        public AreaService(IAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<AreaDto> CreateAsync(AreaCreateDto dto)
        {
            var entity = AreaMapper.ToEntity(dto);
            _dbContext.Areas.Add(entity);

            await _dbContext.SaveChangesAsync();
            
            return AreaMapper.ToDto(entity);
        }


        public async Task<List<AreaDto>?> GetAllAsync(AreaFilterDto filter)
        {
            var query = AreaMapper.ApplyFilter(_dbContext.Areas.AsQueryable(), filter);
            var res = await query.ToListAsync();
            return AreaMapper.ToDto(res);
        }

        public async Task<AreaDto?> GetByIdAsync(int id)
        {
            var res = await _dbContext.Areas.Where(e=> e.Id == id).FirstOrDefaultAsync();
            if(res!= null)
                return AreaMapper.ToDto(res!);
            return default;
        }

        public async Task<bool> UpdateAsync(AreaUpdateDto dto)
        {
            var entity = await _dbContext.Areas.FirstOrDefaultAsync(e => e.Id == dto.Id);
            if(entity == null)
                return false;

            AreaMapper.ToExistingEntity(entity, dto);
            var res = await _dbContext.SaveChangesAsync();

            return res > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbContext.Areas.FindAsync(id);
            if (entity == null)
                return false;

            _dbContext.Remove(entity);
            var res = await _dbContext.SaveChangesAsync();

            return res > 0;
        }
    }
}
