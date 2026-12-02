using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Spooky.Content.Tiles.Catacomb.Furniture;
using Spooky.Content.Tiles.SpookyBiome;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class BookshelfItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Bookshelf>());
            Item.width = 16;
			Item.height = 16;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ModContent.ItemType<SpookyWoodItem>(), 5)
            .AddIngredient(ModContent.ItemType<TombBooksItem>(), 5)
            .AddTile(TileID.WorkBenches)
            .Register();
        }
    }
}