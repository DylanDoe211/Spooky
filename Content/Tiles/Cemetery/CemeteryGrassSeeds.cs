using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.Audio;

using Spooky.Core;
using Spooky.Content.Tiles.Catacomb;
using Spooky.Content.Tiles.Shipyard;

namespace Spooky.Content.Tiles.Cemetery
{
	[LegacyName("CatacombGrassSeeds")]
    public class CemeteryGrassSeeds : ModItem
	{
        public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 25;
			ItemID.Sets.GrassSeeds[Type] = true;
			ItemID.Sets.GrassSeedDirtTiles[Type] = [ModContent.TileType<CemeteryDirt>(), ModContent.TileType<CatacombBrick1Safe>(), 
			ModContent.TileType<CatacombBrick2Safe>(),ModContent.TileType<BlackSand>(), ModContent.TileType<BlackSandstone>()];
			ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true; // Seeds are not recovered when grass tiles are destroyed
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<CemeteryGrass>());
			Item.value = Item.buyPrice(copper: 20);
		}
    }
}