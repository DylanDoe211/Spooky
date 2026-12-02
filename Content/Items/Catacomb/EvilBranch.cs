using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;

using Spooky.Content.Projectiles.Catacomb;

namespace Spooky.Content.Items.Catacomb
{
    public class EvilBranch : ModItem
    {
		private float swingArc;

        public override void SetDefaults()
        {
            Item.damage = 125;
			Item.DamageType = DamageClass.Generic;
			Item.noUseGraphic = true;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.channel = true;
            Item.width = 64;
            Item.height = 80;
            Item.useTime = 25;
			Item.useAnimation = 25;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 3;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.buyPrice(gold: 50);
            Item.UseSound = SoundID.Item76 with { Volume = 0.5f };
            Item.shoot = ModContent.ProjectileType<EvilBranchProj>();
            Item.shootSpeed = 1f;
        }

        public override bool CanUseItem(Player player)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<EvilBranchProj>()] <= 0;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			float oldSwingArc = swingArc;
			while (oldSwingArc == swingArc)
			{
				swingArc = Main.rand.NextFromList(4f, 3.14f, 2f, 1.7f, -4f, -3.14f, -2f, -1.7f);
			}

			Projectile.NewProjectileDirect(source, position, velocity * 0.1f, type, damage, knockback, player.whoAmI, swingArc);
			
			return false;
		}
    }
}