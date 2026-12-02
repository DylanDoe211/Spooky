using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class SigilBannerPurpleItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SigilBannerPurple>());
            Item.width = 16;
			Item.height = 16;
        }
    }
}