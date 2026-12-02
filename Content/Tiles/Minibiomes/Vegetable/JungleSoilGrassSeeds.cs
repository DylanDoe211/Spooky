using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.Audio;

namespace Spooky.Content.Tiles.Minibiomes.Vegetable
{
    public class JungleSoilGrassSeeds : ModItem
	{
        public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 25;
			ItemID.Sets.GrassSeeds[Type] = true;
			ItemID.Sets.GrassSeedDirtTiles[Type] = [ModContent.TileType<JungleSoil>()];
			ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true; // Seeds are not recovered when grass tiles are destroyed
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<JungleSoilGrass>());
			Item.value = Item.buyPrice(copper: 20);
		}
    }
}