using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class SigilBannerRedItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SigilBannerRed>());
            Item.width = 16;
			Item.height = 16;
        }
    }
}