using RestauranteAPI.Repositories;

namespace RestauranteAPI.Services
{
    public class ComboService : IComboService
    {
        private readonly IComboRepository _comboRepository;

        private readonly IPlatoPrincipalRepository _platoprincipalrepository;
        private readonly IBebidaRepository _bebidarepository;
        private readonly IPostreRepository _postrerepository;

        public ComboService(IComboRepository comboRepository, IPlatoPrincipalRepository platoprincipalrepository, IBebidaRepository bebidarepository, IPostreRepository postrerepository)
        {
            _comboRepository = comboRepository;
            _platoprincipalrepository = platoprincipalrepository;
            _bebidarepository = bebidarepository;
            _postrerepository = postrerepository;

        }

        public async Task<double> CalcularPrecio(ComboCreateDTO combo1)
        {
            var IdPlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(combo1.PlatoPrincipalId);
            var IdPostre = await _postrerepository.GetByIdAsync(combo1.PostreId);
            var IdBebida = await _bebidarepository.GetByIdAsync(combo1.BebidaId);

            var precioTotal = IdPlatoPrincipal.Precio + IdPostre.Precio + IdBebida.Precio;
            combo1.Precio = precioTotal * (1 - (combo1.Descuento / 100));
            return combo1.Precio;
        }



        public async Task<List<ComboCreateDTO>> GetAllAsync()
        {
            var combos = await _comboRepository.GetAllAsync();
            foreach (var combo in combos)
            {
                combo.Precio = await CalcularPrecio(combo);
                combo.Nombre = $"Combo{combo.Id}";
            }

            return combos;
        }

        public async Task AddAsync(ComboCreateDTO combo1)
        {


            //Comprueba que esos ids de los productos existen en bd
            var IdPlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(combo1.PlatoPrincipalId);
            var IdPostre = await _postrerepository.GetByIdAsync(combo1.PostreId);
            var IdBebida = await _bebidarepository.GetByIdAsync(combo1.BebidaId);

            if (IdPlatoPrincipal == null || IdPostre == null || IdBebida == null)
            {
                throw new NotImplementedException();
            }

            if (combo1.Descuento < 0 || combo1.Descuento > 100)
            {
                throw new ArgumentException("El descuento debe estar entre 0 y 100.");
            }

            await _comboRepository.AddAsync(combo1);


        }

        public async Task<ComboCreateDTO?> GetByIdAsync(int id)
        {
            var combo = await _comboRepository.GetByIdAsync(id);

            if (combo == null || combo.Id < 0)
                throw new ArgumentException("El ID debe ser mayor que cero o no existe.");
            
            combo.Precio = await CalcularPrecio(combo);

            return await _comboRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(ComboCreateDTO combo1)
        {
            var IdPlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(combo1.PlatoPrincipalId);
            var IdPostre = await _postrerepository.GetByIdAsync(combo1.PostreId);
            var IdBebida = await _bebidarepository.GetByIdAsync(combo1.BebidaId);

            if (IdPlatoPrincipal == null || IdPostre == null || IdBebida == null)
            {
                throw new NotImplementedException();
            }

            if (combo1.Descuento < 0 || combo1.Descuento > 100)
            {
                throw new ArgumentException("El descuento debe estar entre 0 y 100.");
            }

            await _comboRepository.UpdateAsync(combo1);

        }

        public async Task DeleteAsync(int id)
        {
            var combo = await _comboRepository.GetByIdAsync(id);

            if (combo == null || combo.Id < 0)
            {
                throw new ArgumentException("El ID debe ser mayor que cero o no existe.");
            }

            await _comboRepository.DeleteAsync(id);
        }
    }
}
