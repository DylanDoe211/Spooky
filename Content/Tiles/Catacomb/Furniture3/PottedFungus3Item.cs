using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class PottedFungus3Item : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<PottedFungus3>());
            Item.width = 16;
			Item.height = 16;
        }
    }
}