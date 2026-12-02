using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

using Spooky.Core;
using Spooky.Content.Dusts;
using Spooky.Content.Tiles.Catacomb;
using Spooky.Content.Tiles.Cemetery;
using Spooky.Content.Tiles.Shipyard.Ambient;
using Spooky.Content.Tiles.Shipyard.Furniture;

namespace Spooky.Content.Tiles.Shipyard
{
	public class BlackSandGrass : ModTile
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
			TileID.Sets.NeedsGrassFramingDirt[Type] = ModContent.TileType<BlackSand>();
            AddMapEntry(new Color(52, 102, 46));
            DustType = ModContent.DustType<CemeteryGrassDust>();
			HitSound = SoundID.Dig;
		}

		public override void RandomUpdate(int i, int j)
        {
           	Tile Tile = Framing.GetTileSafely(i, j);
			Tile Below = Framing.GetTileSafely(i, j + 1);
            Tile Above = Framing.GetTileSafely(i, j - 1);

            if (!Above.HasTile && !Tile.BottomSlope && !Tile.TopSlope && !Tile.IsHalfBlock) 
            {
				//conch shell
				if (Main.rand.NextBool(15))
                {
					TileGlobal.PlaceObject(i, j - 1, (ushort)ModContent.TileType<QueenShell>(), true, Main.rand.Next(0, 2));
				}

				//grow small weeds
                if (Main.rand.NextBool(10) && Above.LiquidAmount <= 0)
                {
                    TileGlobal.PlaceObject(i, j - 1, (ushort)ModContent.TileType<PaleSeaOats>(), true, Main.rand.Next(0, 14));
				}

				//grow bleached corals
                if (Main.rand.NextBool(10) && Above.LiquidAmount > 0 && Above.LiquidType == LiquidID.Water)
                {
                    TileGlobal.PlaceObject(i, j - 1, ModContent.TileType<BleachedCoral>(), true, Main.rand.Next(0, 8));
				}

				//giant bleached coral 
                if (Main.rand.NextBool(15) && Above.LiquidAmount > 0 && Above.LiquidType == LiquidID.Water)
                {
                    ushort[] GiantCorals = new ushort[] { (ushort)ModContent.TileType<BleachedCoralGiant1>(), (ushort)ModContent.TileType<BleachedCoralGiant2>(), (ushort)ModContent.TileType<BleachedCoralGiant3>(),
                    (ushort)ModContent.TileType<BleachedCoralGiant4>(), (ushort)ModContent.TileType<BleachedCoralGiant5>(), (ushort)ModContent.TileType<BleachedCoralGiant6>() };
                    TileGlobal.PlaceObject(i, j - 1, Main.rand.Next(GiantCorals), true);
                }
			}

			//spread grass
            List<Point> adjacents = TileGlobal.OpenAdjacents(i, j, ModContent.TileType<BlackSand>());

            if (adjacents.Count > 0)
            {
                Point tilePoint = adjacents[Main.rand.Next(adjacents.Count)];
                if (TileGlobal.HasOpening(tilePoint.X, tilePoint.Y))
                {
                    Framing.GetTileSafely(tilePoint.X, tilePoint.Y).TileType = (ushort)ModContent.TileType<BlackSandGrass>();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendTileSquare(-1, tilePoint.X, tilePoint.Y, 1, TileChangeType.None);
                    }
                }
            }
		}
	}
}
