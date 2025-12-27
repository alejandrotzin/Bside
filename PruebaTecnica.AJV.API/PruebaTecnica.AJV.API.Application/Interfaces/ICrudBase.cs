
namespace PruebaTecnica.AJV.API.Application.Interfaces
{
    public interface ICrudBase<TDto, TCreate, TUpdate, TFilter>
    {
        Task<TDto> CreateAsync(TCreate dto);
        Task<TDto?> GetByIdAsync(int id);
        Task<List<TDto>?> GetAllAsync(TFilter filter);
        Task<bool> UpdateAsync(TUpdate dto);
        Task<bool> DeleteAsync(int id);
    }
}
