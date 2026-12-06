using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Spooky.Content.Tiles.Christmas;

namespace Spooky.Content.Items.Christmas.Armor
{
	[AutoloadEquip(EquipType.Body)]
	public class YuletideBody : ModItem
	{
		public override void SetDefaults() 
		{
			Item.defense = 4;
			Item.width = 34;
			Item.height = 24;
			Item.rare = ItemRarityID.Blue;
		}

		public override void UpdateEquip(Player player) 
		{
			player.manaCost -= 0.1f;
		}

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ModContent.ItemType<ChristmasWoodItem>(), 30)
            .AddTile(TileID.Anvils)
            .Register();
        }
	}
}