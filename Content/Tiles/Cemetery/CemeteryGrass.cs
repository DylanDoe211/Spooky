using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

using Spooky.Core;
using Spooky.Content.Dusts;
using Spooky.Content.Tiles.Catacomb;
using Spooky.Content.Tiles.Cemetery.Ambient;
using Spooky.Content.Tiles.Cemetery.Furniture;
using Spooky.Content.Tiles.Shipyard;

namespace Spooky.Content.Tiles.Cemetery
{
    [LegacyName("CatacombBrickMoss")]
    [LegacyName("CatacombGrass")]
	public class CemeteryGrass : ModTile
	{
		public override void SetStaticDefaults()
		{
            Main.tileMergeDirt[Type] = true;
            Main.tileBlendAll[Type] = true;
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
            TileID.Sets.CanBeDugByShovel[Type] = true;
            TileID.Sets.BlockMergesWithMergeAllBlock[Type] = true;
            TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = false;
			TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
			TileID.Sets.ChecksForMerge[Type] = true;
			TileID.Sets.NeedsGrassFraming[Type] = true;
			TileID.Sets.NeedsGrassFramingDirt[Type] = ModContent.TileType<CemeteryDirt>();
            AddMapEntry(new Color(52, 102, 46));
            DustType = ModContent.DustType<CemeteryGrassDust>();
            MineResist = 0.1f;
		}

        public override void OverridePlacementTile(int i, int j, Item item, ref int tileToCreate, ref int previewPlaceStyle, ref int? forcedRandom, ref bool? overrideCanPlace) 
        {
			// When this tile is about to be placed, this method allows us to change which tile is actually placed depending on the existing "dirt" tile at the target location. 
            // This is how grass tiles can support multiple "dirt" tiles. This method can be removed for grass tiles that do not have alternate "dirt" tiles.
			Tile tile = Main.tile[i, j];
			if (tile.HasTile)
            {
				if (tile.TileType == ModContent.TileType<CatacombBrick1Safe>()) 
                {
					tileToCreate = ModContent.TileType<CatacombBrick1GrassSafe>();
				}
				if (tile.TileType == ModContent.TileType<CatacombBrick2Safe>()) 
                {
					tileToCreate = ModContent.TileType<CatacombBrick2GrassSafe>();
				}
                if (tile.TileType == ModContent.TileType<BlackSand>()) 
                {
					tileToCreate = ModContent.TileType<BlackSandGrass>();
				}
                if (tile.TileType == ModContent.TileType<BlackSandstone>()) 
                {
					tileToCreate = ModContent.TileType<BlackSandstoneMoss>();
				}
			}

			return;
		}

        public override void RandomUpdate(int i, int j)
        {
            Tile Tile = Framing.GetTileSafely(i, j);
			Tile Below = Framing.GetTileSafely(i, j + 1);
            Tile Above = Framing.GetTileSafely(i, j - 1);

            if (!Below.HasTile && Below.LiquidAmount <= 0 && !Tile.BottomSlope) 
            {
                //grow vines
                if (Main.rand.NextBool(15)) 
                {
                    WorldGen.PlaceTile(i, j + 1, (ushort)ModContent.TileType<CemeteryVines>(), true);
					NetMessage.SendTileSquare(-1, i, j + 1, 1, TileChangeType.None);
				}
            }

            if (!Above.HasTile && Above.LiquidAmount <= 0 && !Tile.BottomSlope && !Tile.TopSlope && !Tile.IsHalfBlock) 
            {
                //grow weeds
                if (Main.rand.NextBool(10))
                {
                    TileGlobal.PlaceObject(i, j - 1, (ushort)ModContent.TileType<CemeteryWeeds>(), true, Main.rand.Next(0, 18));
				}

                //place mysterious tombstones
                if (Main.rand.NextBool(60))
                {
                    TileGlobal.PlaceObject(i, j - 1, (ushort)ModContent.TileType<MysteriousTombstone>(), true, Main.rand.Next(0, 3));
                }
            }

            //spread grass
            List<Point> adjacents = TileGlobal.OpenAdjacents(i, j, ModContent.TileType<CemeteryDirt>());

            if (adjacents.Count > 0)
            {
                Point tilePoint = adjacents[Main.rand.Next(adjacents.Count)];
                if (TileGlobal.HasOpening(tilePoint.X, tilePoint.Y))
                {
                    Framing.GetTileSafely(tilePoint.X, tilePoint.Y).TileType = (ushort)ModContent.TileType<CemeteryGrass>();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendTileSquare(-1, tilePoint.X, tilePoint.Y, 1, TileChangeType.None);
                    }
                }
            }
        }
	}
}
