using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.DataStructures;
using Terraria.Enums;
using Microsoft.Xna.Framework;

using Spooky.Content.Items.Catacomb.Misc;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class BookshelfLore : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
			Main.tileSolid[Type] = false;
            Main.tileSolidTop[Type] = true;
			Main.tileTable[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
			TileObjectData.newTile.Width = 4;
			TileObjectData.newTile.Height = 2;
			TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.Origin = new Point16(2, 1);
			TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 4;
			TileObjectData.addTile(Type);
            AddMapEntry(new Color(65, 52, 32));
            DustType = DustID.WoodFurniture;
            HitSound = SoundID.Dig;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) 
        {
            num = fail ? 1 : 3;
        }

        public override void NearbyEffects(int i, int j, bool closer)
		{
			if (Main.rand.NextBool(60))
			{
				int NewDust = Dust.NewDust(new Vector2((i * 16) + 6, (j * 16) + 6), 1, 1, DustID.CopperCoin);
                Main.dust[NewDust].noLight = true;
                Main.dust[NewDust].velocity.X = 0;
                Main.dust[NewDust].velocity.Y = Main.rand.NextFloat(-0.5f, 0);
			}
		}
    }
}