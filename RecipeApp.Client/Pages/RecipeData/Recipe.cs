using System.ComponentModel.DataAnnotations;

namespace RecipeApp.Client.Pages.RecipeData
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;

        public string? ImageUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // store the user id of the creator (server stores navigation)
        public string? UserId { get; set; }
    }
}
