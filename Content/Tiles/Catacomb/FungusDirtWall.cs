using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ReLogic.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

using Spooky.Core;

namespace Spooky.Content.Tiles.Catacomb
{
    public class FungusDirtWall : ModWall 
    {
        private static Asset<Texture2D> MergeTexture;

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            AddMapEntry(new Color(51, 39, 38));
			RegisterItemDrop(ModContent.ItemType<FungusDirtWallItem>());
			DustType = DustID.Mud;
        }

        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            MergeTexture ??= ModContent.Request<Texture2D>(Texture + "Merge");

			Vector2 pos = TileGlobal.TileCustomPosition(i, j);
			Color color = TileGlobal.GetWallColorWithPaint(i, j, Lighting.GetColor(i, j));

			//do not draw any fancy grass on the wall if its merged with a surrounding wall
			if (Main.tile[i, j + 1].WallType == ModContent.WallType<CatacombBrickWall3>() || Main.tile[i - 1, j].WallType == ModContent.WallType<CatacombBrickWall3>() ||
			Main.tile[i, j - 1].WallType == ModContent.WallType<CatacombBrickWall3>() || Main.tile[i + 1, j].WallType == ModContent.WallType<CatacombBrickWall3>())
			{
				//down wall merge
				if (Main.tile[i, j + 1].WallType == ModContent.WallType<CatacombBrickWall3>())
				{
					spriteBatch.Draw(MergeTexture.Value, pos, new Rectangle(18 * 0, 0, 16, 16), color);
				}
				//left wall merge
				if (Main.tile[i - 1, j].WallType == ModContent.WallType<CatacombBrickWall3>())
				{
					spriteBatch.Draw(MergeTexture.Value, pos, new Rectangle(18 * 1, 0, 16, 16), color);
				}
				//up wall merge
				if (Main.tile[i, j - 1].WallType == ModContent.WallType<CatacombBrickWall3>())
				{
					spriteBatch.Draw(MergeTexture.Value, pos, new Rectangle(18 * 2, 0, 16, 16), color);
				}
				//right wall merge
				if (Main.tile[i + 1, j].WallType == ModContent.WallType<CatacombBrickWall3>())
				{
					spriteBatch.Draw(MergeTexture.Value, pos, new Rectangle(18 * 3, 0, 16, 16), color);
				}
			}
		}

        public override bool CanExplode(int i, int j)
		{
			return false;
		}

        public override void KillWall(int i, int j, ref bool fail)
        {
            fail = !Flags.EscapedDeath;
        }

		public override bool CanBeTeleportedTo(int i, int j, Player player, string context)
		{
			return Flags.CatacombKey3;
		}
	}

	public class FungusDirtWallSafe : ModWall 
    {
        public override string Texture => "Spooky/Content/Tiles/Catacomb/CatacombBrickWall3";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            AddMapEntry(new Color(29, 24, 35));
            DustType = DustID.Stone;
        }
    }
}