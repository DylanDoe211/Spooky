using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Spooky.Core;

namespace Spooky.Content.Tiles.Catacomb
{
    public class CatacombBrickWall3Item : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<CatacombBrickWall3UnsafeItem>();
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<CatacombBrickWall3Safe>());
            Item.width = 16;
			Item.height = 16;
        }

		public override void AddRecipes()
        {
            CreateRecipe(4)
            .AddIngredient(ModContent.ItemType<CatacombBrick3Item>())
			.AddDecraftCondition(Condition.DownedGolem)
			.AddTile(TileID.WorkBenches)
            .Register();
        }
    }
}