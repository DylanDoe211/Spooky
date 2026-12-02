using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Items.Catacomb.Misc
{
	public class EvilHorn : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 36;
			Item.rare = ItemRarityID.Quest;
            Item.maxStack = 9999;
		}
	}
}