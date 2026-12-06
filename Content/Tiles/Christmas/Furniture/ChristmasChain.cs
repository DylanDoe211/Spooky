using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using Spooky.Content.NPCs.Boss.Daffodil;
using System;
using ReLogic.Content;

namespace Spooky.Content.Tiles.Christmas.Furniture
{
	[LegacyName("ChristmasLightRope")]
	public class ChristmasChain : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = false;
			Main.tileRope[Type] = true;
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = false;
			Main.tileLighted[Type] = true;
			AddMapEntry(new Color(93, 101, 101));
            DustType = DustID.Stone;
		}
	}
}
