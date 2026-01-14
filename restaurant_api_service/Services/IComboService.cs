using Models;

namespace RestauranteAPI.Repositories
{
    public interface IComboService
    {

        Task<double> CalcularPrecio(ComboCreateDTO combo1);
        Task<List<ComboCreateDTO>> GetAllAsync();

        Task<ComboCreateDTO?> GetByIdAsync(int id);

        Task AddAsync(ComboCreateDTO combo1);

        Task UpdateAsync(ComboCreateDTO combo);
        Task DeleteAsync(int id);

    }
}
