using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Repositories;

namespace RestauranteAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class ComboController : ControllerBase
   {

    private readonly IComboService _comboService;

    public ComboController(IComboService comboService)
        {
            _comboService = comboService;
        }
    
        [HttpGet]
        public async Task<ActionResult<List<ComboCreateDTO>>> GetCombos()
        {
            var combos = await _comboService.GetAllAsync();
            return Ok(combos);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ComboCreateDTO>> GetCombo(int id)
        {
            var combo = await _comboService.GetByIdAsync(id);
            if (combo == null)
            {
                return NotFound();
            }
            return Ok(combo);
        }

        [HttpPost]
        public async Task<ActionResult<ComboCreateDTO>> CreateCombo(ComboCreateDTO combo1)
        {
            await _comboService.AddAsync(combo1);
            return Ok("Combo creado correctamente");
        }

       [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCombo(int id, ComboCreateDTO updatedCombo)
        {
            var existingCombo = await _comboService.GetByIdAsync(id);
            if (existingCombo == null)
            {
                return NotFound();
            }

            // Actualizar el combo existente
            existingCombo.PlatoPrincipalId = updatedCombo.PlatoPrincipalId;
            existingCombo.BebidaId = updatedCombo.BebidaId;
            existingCombo.PostreId = updatedCombo.PostreId;
            existingCombo.Descuento = updatedCombo.Descuento;

            await _comboService.UpdateAsync(existingCombo);
            return NoContent();
        }

        ///Cambio necesario///
  
       [HttpDelete("{id}")]
       public async Task<IActionResult> DeleteCombo(int id)
       {
           var combo = await _comboService.GetByIdAsync(id);
           if (combo == null)
           {
               return NotFound();
           }
           await _comboService.DeleteAsync(id);
           return NoContent();
       }

   }
}