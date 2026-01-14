using Models;

namespace RestauranteAPI.Repositories
{
    public interface IComboRepository
    {
        Task<List<ComboCreateDTO>> GetAllAsync();
        Task<ComboCreateDTO?> GetByIdAsync(int id);
        Task AddAsync(ComboCreateDTO combo);
        Task UpdateAsync(ComboCreateDTO combo);
        Task DeleteAsync(int id);
    }
}
