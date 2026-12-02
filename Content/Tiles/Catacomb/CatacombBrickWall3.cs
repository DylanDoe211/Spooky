using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

using Spooky.Core;

namespace Spooky.Content.Tiles.Catacomb
{
    public class CatacombBrickWall3 : ModWall 
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            Main.wallBlend[Type] = ModContent.WallType<FungusDirtWall>();
            AddMapEntry(new Color(25, 37, 25));
			RegisterItemDrop(ModContent.ItemType<CatacombBrickWall3Item>());
			DustType = DustID.DungeonGreen;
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

	public class CatacombBrickWall3Safe : ModWall 
    {
        public override string Texture => "Spooky/Content/Tiles/Catacomb/CatacombBrickWall3";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            AddMapEntry(new Color(25, 37, 25));
            DustType = DustID.DungeonGreen;
        }
    }
}