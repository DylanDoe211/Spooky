using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class LibraryCandleItem : ModItem
    {
        public override string Texture => "Spooky/Content/Tiles/Catacomb/Furniture3/LibraryCandle";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<LibraryCandle>());
            Item.width = 16;
			Item.height = 16;
        }
    }
}