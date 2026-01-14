using Models;

namespace RestauranteAPI.Repositories
{
    public interface IMenuDiaService
    {

        Task<double> CalcularPrecio(MenuDia menu1);

        Task<List<MenuDia>> GetAllAsync();

        Task<MenuDia?> GetByIdAsync(int id);

        Task AddAsync(MenuDiaCreateDTO menu1);

        Task UpdateAsync(MenuDia menu1);
        Task DeleteAsync(int id);

    }
}
