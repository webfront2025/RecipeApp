namespace RecipeApp.Models
{
    public class FavoriteRecipe
    {
        public int Id { get; set; }

        // 🔹 The user who favorites this recipe
        public string UserId { get; set; } = string.Empty;

        // 🔹 The recipe being favorited
        public int RecipeId { get; set; }

        public Recipe? Recipe { get; set; }
    }
}
