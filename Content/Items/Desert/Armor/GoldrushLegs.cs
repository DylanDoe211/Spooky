using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Spooky.Content.Items.Desert.Armor
{
	[AutoloadEquip(EquipType.Legs)]
	public class GoldrushLegs : ModItem
	{
		public override void SetStaticDefaults()
        {
			ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<GoldrushHead>();
		}

		public override void SetDefaults() 
		{
			Item.defense = 3;
			Item.width = 38;
			Item.height = 22;
			Item.rare = ItemRarityID.Blue;
		}

		public override void UpdateEquip(Player player) 
		{
			player.pickSpeed -= 0.1f;
		}
	}
}