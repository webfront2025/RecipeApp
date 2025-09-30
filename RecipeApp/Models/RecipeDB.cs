
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace RecipeApp.Models
{
    public class RecipeDB :DbContext
    {
        public RecipeDB(DbContextOptions<RecipeDB> options) : base(options)
        { 
        }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<FavoriteRecipe> FavoriteRecipes { get; set; }

    }
}
