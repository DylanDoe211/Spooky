using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

using Spooky.Content.Items.Minibiomes.Armor;

namespace Spooky.Content.Tiles.Minibiomes.Desert.Ambient
{
    public class MinerArmor1 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
			TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(154, 80, 36));
            DustType = DustID.YellowStarfish;
            HitSound = SoundID.Dig;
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

        public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
            yield return new Item(ModContent.ItemType<GoldrushHead>(), 1);
        }
    }

    public class MinerArmor2 : MinerArmor1
    {
        public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
            yield return new Item(ModContent.ItemType<GoldrushBody>(), 1);
        }
    }

    public class MinerArmor3 : MinerArmor1
    {
        public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
            yield return new Item(ModContent.ItemType<GoldrushLegs>(), 1);
        }
    }

    public class MinerArmor4 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(154, 80, 36));
            DustType = DustID.YellowStarfish;
            HitSound = SoundID.Dig;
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

        public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
            yield return new Item(ModContent.ItemType<GoldrushHead>(), 1);
            yield return new Item(ModContent.ItemType<GoldrushBody>(), 1);
            yield return new Item(ModContent.ItemType<GoldrushLegs>(), 1);
        }
    }
}