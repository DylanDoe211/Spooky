using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;

using Spooky.Content.Items.Desert;
using Spooky.Content.Items.Desert.Armor;
using Spooky.Content.Items.Slingshots;

namespace Spooky.Content.Items.Fishing.Crate
{
    public class TarSurpriseEgg : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
			Item.height = 28;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Green;
			Item.value = Item.buyPrice(gold: 1);
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup) 
		{
			itemGroup = ContentSamples.CreativeHelper.ItemGroup.Crates;
		}
        
        public override bool CanRightClick() 
		{
			return true;
		}

        public override void ModifyItemLoot(ItemLoot itemLoot) 
		{
			int[] Weapons = new int[]
            { 
                ModContent.ItemType<GoldrushPickaxe>(), 
                ModContent.ItemType<TarBomb>(), 
                ModContent.ItemType<TarGun>(), 
                ModContent.ItemType<TarFeatherTome>(), 
                ModContent.ItemType<TarFlinger>()
            };

			itemLoot.Add(ItemDropRule.OneFromOptions(1, Weapons));

            int[] Armors = new int[]
            {
                ModContent.ItemType<GoldrushHead>(), 
                ModContent.ItemType<GoldrushBody>(), 
                ModContent.ItemType<GoldrushLegs>()
            };

			itemLoot.Add(ItemDropRule.OneFromOptions(2, Armors));
        }
    }
}