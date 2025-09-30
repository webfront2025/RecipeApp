namespace RecipeApp.Client.Pages.RecipeData
{
    public class FavoriteRecipe
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int RecipeId { get; set; }
        public Recipe? Recipe { get; set; }
    }
}
