using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.Audio;

namespace Spooky.Content.Tiles.SpookyBiome
{
    public class MushroomMossSeeds : ModItem
	{
        public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 25;
			ItemID.Sets.GrassSeeds[Type] = true;
			ItemID.Sets.GrassSeedDirtTiles[Type] = [ModContent.TileType<SpookyStone>()];
			ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<MushroomMoss>());
			Item.value = Item.buyPrice(copper: 20);
		}
    }
}