using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Spooky.Content.Items;

namespace Spooky.Content.Tiles.Blooms
{
	public class EvilHorn : ModItem
	{
		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<EvilHornPlant>());
			Item.width = 34;
			Item.height = 40;
			Item.noUseGraphic = true;
			Item.rare = ModContent.RarityType<BloomHMRarity>();
		}
	}
}