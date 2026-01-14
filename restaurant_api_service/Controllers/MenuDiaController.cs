using Microsoft.AspNetCore.Mvc;
using Models;
using RestauranteAPI.Repositories;

namespace RestauranteAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class MenuDiaController : ControllerBase
   {

    private readonly IMenuDiaService _menuDiaService;

    public MenuDiaController(IMenuDiaService menuDiaService)
        {
            _menuDiaService = menuDiaService;
        }
    
        [HttpGet]
        public async Task<ActionResult<List<MenuDia>>> GetMenus()
        {
            var menusDia = await _menuDiaService.GetAllAsync();
            return Ok(menusDia);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<MenuDia>> GetMenusById(int id)
        {
            var menuDia = await _menuDiaService.GetByIdAsync(id);
            if (menuDia == null)
            {
                return NotFound();
            }
            return Ok(menuDia);
        }

        [HttpPost]
        public async Task<ActionResult<MenuDiaCreateDTO>> CreateCombo(MenuDiaCreateDTO menu1)
        {
            await _menuDiaService.AddAsync(menu1);
            return Ok("Combo creado correctamente");
        }

       [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCombo(int id, MenuDiaCreateDTO updatedmenu)
        {
            var existingMenu = await _menuDiaService.GetByIdAsync(id);
            if (existingMenu == null)
            {
                return NotFound();
            }

            existingMenu.PlatoPrincipal.Id = updatedmenu.PlatoPrincipalId;
            existingMenu.Bebida.Id = updatedmenu.BebidaId;
            existingMenu.Postre.Id = updatedmenu.PostreId;
            existingMenu.Fecha = updatedmenu.Fecha;

            await _menuDiaService.UpdateAsync(existingMenu); 
            return NoContent();
        }

  
       [HttpDelete("{id}")]
       public async Task<IActionResult> DeleteCombo(int id)
       {
           var combo = await _menuDiaService.GetByIdAsync(id);
           if (combo == null)
           {
               return NotFound();
           }
           await _menuDiaService.DeleteAsync(id);
           return NoContent();
       }

   }
}