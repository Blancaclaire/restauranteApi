using Models;
using RestauranteAPI.Repositories;

namespace RestauranteAPI.Services
{
    public class MenuDiaService : IMenuDiaService
    {

        private readonly IMenuDiaRepository _menuDiaRepository;
        private readonly IPlatoPrincipalRepository _platoprincipalrepository;
        private readonly IBebidaRepository _bebidarepository;
        private readonly IPostreRepository _postrerepository;


        public MenuDiaService(IMenuDiaRepository menuDiaRepository, IPlatoPrincipalRepository platoprincipalrepository, IBebidaRepository bebidarepository, IPostreRepository postrerepository)
        {
            _menuDiaRepository = menuDiaRepository;
            _platoprincipalrepository = platoprincipalrepository;
            _bebidarepository = bebidarepository;
            _postrerepository = postrerepository;

        }

        public async Task AddAsync(MenuDiaCreateDTO menu1)
        {
            var IdPlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(menu1.PlatoPrincipalId);
            var IdPostre = await _postrerepository.GetByIdAsync(menu1.PostreId);
            var IdBebida = await _bebidarepository.GetByIdAsync(menu1.BebidaId);


            if (IdPlatoPrincipal == null || IdPostre == null || IdBebida == null)
            {
                throw new NotImplementedException();
            }

            //No se genera ni precio ni nombre porque no va a base de datos

            await _menuDiaRepository.AddAsync(menu1);


        }

        public async Task<double> CalcularPrecio(MenuDia menu1)
        {
            var IdPlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(menu1.PlatoPrincipal.Id);
            var IdPostre = await _postrerepository.GetByIdAsync(menu1.Postre.Id);
            var IdBebida = await _bebidarepository.GetByIdAsync(menu1.Bebida.Id);

            if (IdPlatoPrincipal == null || IdPostre == null || IdBebida == null)
            {
                throw new NotImplementedException();
            }
            menu1.Precio = IdPlatoPrincipal.Precio + IdPostre.Precio + IdBebida.Precio;
            return menu1.Precio;
        }




        public async Task<List<MenuDia?>> GetAllAsync()
        {
            var menus = await _menuDiaRepository.GetAllAsync();
            foreach (var me in menus)
            {
                me.Precio = await CalcularPrecio(me);
                me.Nombre = $"Menu Del Dia {me.Id}";
            }
            return menus;

        }

        public async Task<MenuDia?> GetByIdAsync(int id)
        {

            var menu1 = await _menuDiaRepository.GetByIdAsync(id);

            if (menu1 == null || menu1.Id < 0)
                throw new ArgumentException("El ID debe ser mayor que cero o no existe.");

            menu1.Precio = await CalcularPrecio(menu1);

            return await _menuDiaRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(MenuDia menu1)
        {
            var IdPlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(menu1.PlatoPrincipal.Id);
            var IdPostre = await _postrerepository.GetByIdAsync(menu1.Postre.Id);
            var IdBebida = await _bebidarepository.GetByIdAsync(menu1.Bebida.Id);


            if (IdPlatoPrincipal == null || IdPostre == null || IdBebida == null)
            {
                throw new NotImplementedException();
            }

            await _menuDiaRepository.UpdateAsync(menu1);

        }

        public async Task DeleteAsync(int id)
        {
            var menuDia1 = await _menuDiaRepository.GetByIdAsync(id);
            if (menuDia1 == null || menuDia1.Id < 0)
            {
                throw new ArgumentException("El ID debe ser mayor que cero o no existe.");
            }

            await _menuDiaRepository.DeleteAsync(id);
        }
    }
}