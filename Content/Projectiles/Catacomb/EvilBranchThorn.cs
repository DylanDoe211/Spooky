using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ReLogic.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

using Spooky.Core;
using Spooky.Content.Buffs.Debuff;

namespace Spooky.Content.Projectiles.Catacomb
{
    public class EvilBranchThorn : ModProjectile
    {
		float rotValue1 = 0f;
		float rotValue2 = 0f;
		float rotValue3 = 0f;

        private static Asset<Texture2D> ProjTexture;
		private static Asset<Texture2D> SwirlTexture;

        public override void SetDefaults()
		{
			DrawOffsetX = 0;
			DrawOriginOffsetY = -8;
			DrawOriginOffsetX = -80;
			Projectile.width = 2;
			Projectile.height = 2;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.friendly = true;
			Projectile.tileCollide = false;
            Projectile.penetrate = -1;
			Projectile.timeLeft = 600;
		}

		public override bool? CanDamage()
		{
			return Projectile.ai[1] > 0 ? null : false;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 unit = new Vector2(1, 0).RotatedBy(Projectile.rotation);
			float Distance = Projectile.ai[1];

			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + unit * Distance, 8, ref point);
		}

		public override bool PreDraw(ref Color lightColor)
		{
            ProjTexture ??= ModContent.Request<Texture2D>(Texture);
			SwirlTexture ??= ModContent.Request<Texture2D>(Texture + "Swirl");

			if (Projectile.ai[1] > 0)
            {
				Vector2 Scale = new Vector2(1f, Projectile.localAI[2]);

		    	Main.EntitySpriteDraw(ProjTexture.Value, Projectile.Center - Main.screenPosition, 
                new Rectangle(200 - (int)Projectile.ai[1], Projectile.frame, (int)Projectile.ai[1], 76), lightColor, 
                Projectile.rotation, new Vector2(0, 35), Scale, SpriteEffects.None, 0);

				float SwirlScaleMult = Projectile.localAI[2];

				Main.EntitySpriteDraw(SwirlTexture.Value, Projectile.Center - Main.screenPosition, 
                new Rectangle(0, 0, 96, 96), lightColor, rotValue3, new Vector2(48, 48), 1f * SwirlScaleMult, SpriteEffects.None, 0);
				Main.EntitySpriteDraw(SwirlTexture.Value, Projectile.Center - Main.screenPosition, 
                new Rectangle(0, 0, 96, 96), lightColor, rotValue2, new Vector2(48, 48), 0.95f * SwirlScaleMult, SpriteEffects.None, 0);
				Main.EntitySpriteDraw(SwirlTexture.Value, Projectile.Center - Main.screenPosition, 
                new Rectangle(0, 0, 96, 96), lightColor, rotValue1, new Vector2(48, 48), 0.9f * SwirlScaleMult, SpriteEffects.None, 0);
            }

			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
			target.AddBuff(ModContent.BuffType<EvilBranchDebuff>(), 1800);

            if (target.HasBuff(ModContent.BuffType<EvilBranchDebuff>()) && target.CanBeChasedBy(this) && !target.friendly && !target.dontTakeDamage && !NPCID.Sets.CountsAsCritter[target.type])
			{
                if (target.GetGlobalNPC<NPCGlobal>().EvilBranchStatMult > 0.5f)
                {
					for (int numDusts = 0; numDusts <= 15; numDusts++)
					{
						Vector2 randomPos = new Vector2(target.position.X + Main.rand.Next(0, target.width), target.position.Y + Main.rand.Next(0, target.height));

						Vector2 ShootSpeed = Projectile.Center - randomPos;
                        ShootSpeed.Normalize();
                        ShootSpeed *= 15f;

						Dust dust = Dust.NewDustPerfect(randomPos, DustID.Asphalt, ShootSpeed, default, default, 2f);
						dust.noGravity = true;
						dust.velocity = ShootSpeed;
					}

                    target.GetGlobalNPC<NPCGlobal>().EvilBranchStatMult -= 0.02f;
                }
            }
		}

		public override void AI()
		{
			rotValue1 += 0.7f;
			rotValue2 += 0.5f;
			rotValue3 += 0.3f;

			if (Projectile.ai[2] == 0)
			{
				Projectile.rotation = Projectile.ai[0];
				Projectile.localAI[2] = 1;
				Projectile.ai[0] = 0;
				Projectile.ai[2] = 1;
			}

			if (Projectile.ai[0] == 0)
			{
				Projectile.ai[1] += 25;
				if (Projectile.ai[1] >= 200)
				{
					Projectile.ai[1] = 200;
					Projectile.ai[0]++;
				}
			}
			else
			{
				Projectile.localAI[2] -= 0.01f;
				if (Projectile.localAI[2] <= 0)
				{
					Projectile.Kill();
				}
			}
		}
	}
}