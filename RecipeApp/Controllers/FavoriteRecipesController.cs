//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using RecipeApp.Models;

//namespace RecipeApp.Controllers
//{
//    public class FavoriteRecipesController : ControllerBase
//    {
//        private readonly RecipeDB _context;
//        private readonly UserManager<IdentityUser> _userManager;
//        public FavoriteRecipesController(RecipeDB context, UserManager<IdentityUser> userManager)
//        {
//            _context = context;
//            _userManager = userManager;
//        }
//        // GET: api/FavoriteRecipes
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<FavoriteRecipe>>> GetFavorites()
//        {
//            var user = await _userManager.GetUserAsync(User);
//            if (user == null)
//            {
//                return Unauthorized(); //  return 401 if not logged in
//            }
//             var favorites = await _context.FavoriteRecipes
//                                 .Include(f => f.Recipe)
//                                 .Where(f => f.UserId == user.Id)
//                                 .ToListAsync();
//            return favorites;
//        }

//        // POST: api/FavoriteRecipes
//        [HttpPost("{recipeId}")]
//        public async Task<ActionResult<FavoriteRecipe>> AddFavorite(int recipeId)
//        {
//            var user = await _userManager.GetUserAsync(User);
//            if (user == null) return Unauthorized();

//            // Check if already favorited
//            var exists = await _context.FavoriteRecipes
//                                       .AnyAsync(f => f.UserId == user.Id && f.RecipeId == recipeId);
//            if (exists) return BadRequest("Already favorited.");

//            var favorite = new FavoriteRecipe
//            {
//                UserId = user.Id,
//                RecipeId = recipeId
//            };

//            _context.FavoriteRecipes.Add(favorite);
//            await _context.SaveChangesAsync();

//            return CreatedAtAction(nameof(GetFavorites), new { id = favorite.Id }, favorite);
//        }

//        // DELETE: api/FavoriteRecipes/{id}
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> RemoveFavorite(int id)
//        {
//            var user = await _userManager.GetUserAsync(User);
//            if (user == null) return Unauthorized(); //  Check null before using user.Id

//            var favorite = await _context.FavoriteRecipes.FindAsync(id);

//            if (favorite == null) return NotFound();

//            if (favorite.UserId != user.Id) return Forbid();// User is logged in but does not own this favorite

//            _context.FavoriteRecipes.Remove(favorite);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }
//    }
//}

// Throsday 11-09-2025  13:30

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RecipeApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Only logged-in users can add/view/delete favorites
    public class FavoriteRecipesController : ControllerBase
    {
        private readonly RecipeDB _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FavoriteRecipesController(RecipeDB context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/FavoriteRecipes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FavoriteRecipe>>> GetFavorites()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            return await _context.FavoriteRecipes
                                 .Include(f => f.Recipe)
                                 .Where(f => f.UserId == user.Id)
                                 .ToListAsync();
        }

        // POST: api/FavoriteRecipes
        [HttpPost]
        public async Task<ActionResult<FavoriteRecipe>> AddFavorite([FromBody] FavoriteRecipe favorite)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // Avoid duplicates
            var exists = await _context.FavoriteRecipes
                                       .AnyAsync(f => f.UserId == user.Id && f.RecipeId == favorite.RecipeId);
            if (exists) return Conflict("Recipe already in favorites.");

            favorite.UserId = user.Id;

            _context.FavoriteRecipes.Add(favorite);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFavorites), new { id = favorite.Id }, favorite);
        }

        // DELETE: api/FavoriteRecipes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFavorite(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var favorite = await _context.FavoriteRecipes.FindAsync(id);
            if (favorite == null) return NotFound();

            if (favorite.UserId != user.Id) return Forbid();

            _context.FavoriteRecipes.Remove(favorite);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}


