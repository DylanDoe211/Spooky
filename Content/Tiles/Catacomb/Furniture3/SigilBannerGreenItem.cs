using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class SigilBannerGreenItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SigilBannerGreen>());
            Item.width = 16;
			Item.height = 16;
        }
    }
}