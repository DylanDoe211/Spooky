using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
	public class CadaverCatacombItem : ModItem
    {
		public override void SetDefaults() 
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<CadaverCatacomb>());
            Item.width = 16;
			Item.height = 16;
		}
	}
}