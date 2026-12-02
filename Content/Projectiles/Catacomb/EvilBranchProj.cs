using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Enums;
using Terraria.Audio;
using ReLogic.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;

using Spooky.Core;

namespace Spooky.Content.Projectiles.Catacomb
{
	public class EvilBranchProj : ModProjectile
	{
		public int HitboxSize = 150;

		public float SwingTime => Main.player[Projectile.owner].itemTimeMax; //The full duration of the swing
		public ref float SwingArc => ref Projectile.ai[0]; //The full arc of the swing in radians
		public ref float SwingTimer => ref Projectile.ai[1];

		private static Asset<Texture2D> ProjTexture;
		private static Asset<Texture2D> TrailTexture;

		public override void SetDefaults()
		{
			Projectile.Size = new Vector2(10);
			Projectile.DamageType = DamageClass.Generic;
			Projectile.friendly = true;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			ProjTexture ??= ModContent.Request<Texture2D>(Texture);
			TrailTexture ??= ModContent.Request<Texture2D>(Texture + "Trail");

			int swingDir = Math.Sign(SwingArc);
			float VisualsTimer = MathHelper.Min((float)SwingTimer / (SwingTime / 2), 1);

			var effects = Projectile.spriteDirection * swingDir == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
			var origin = new Vector2(6, effects == SpriteEffects.FlipVertically ? 35 : 32); //The handle
			var position = Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY);
			float afterimageLength = 1f * (1.02f - VisualsTimer);

			Color trailColor = Color.Lerp(lightColor.MultiplyRGB(Color.White), lightColor, VisualsTimer);

			for (int i = 20; i > 0; i--)
			{
				var color = Projectile.GetAlpha(trailColor) * (1f - (float)i / Projectile.oldPos.Length);
				float rotation = Projectile.rotation - afterimageLength * i / 2f * Projectile.spriteDirection * swingDir;

				Main.EntitySpriteDraw(TrailTexture.Value, position, null, color, rotation, origin, Projectile.scale, effects);
			}

			Main.EntitySpriteDraw(ProjTexture.Value, position, null, lightColor, Projectile.rotation, origin, Projectile.scale, effects);

			return false;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			int lineWidth = 80;
			var endPos = Projectile.Center + (Vector2.UnitX * (HitboxSize - lineWidth)).RotatedBy(Projectile.rotation);
			float collisionPoint = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, endPos, lineWidth, ref collisionPoint);
		}

		public override void AI()
		{
			Player owner = Main.player[Projectile.owner];

			float easeMult = 1f; //Controls how prominent easing is

			Projectile.spriteDirection = Projectile.direction = owner.direction = Projectile.velocity.X > 0 ? 1 : -1;

			float ease = EaseFunction.EaseCircularOut.Ease(MathHelper.Min((float)SwingTimer / (SwingTime * easeMult), 1));
			float progress = Projectile.direction == -1 ? 1f - ease : ease;

			Projectile.rotation = Projectile.velocity.ToRotation() - SwingArc / 2 + SwingArc * progress;
			Projectile.Center = owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, Projectile.rotation - 1.57f);

			owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - 1.57f);
			owner.heldProj = Projectile.whoAmI;

			SwingTimer++;
			if (SwingTimer < SwingTime - 2)
			{
				owner.itemAnimation = owner.itemTime = Projectile.timeLeft = 2;
			}

			if (SwingTimer == 1)
			{
				SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy with { Volume = SoundID.DD2_EtherianPortalSpawnEnemy.Volume * 15f, PitchVariance = 0.6f }, owner.Center);

				if (Projectile.owner == Main.myPlayer)
                {
                    Vector2 ShootSpeed = Main.MouseWorld - Projectile.Center;
                    ShootSpeed.Normalize();

					Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<EvilBranchThorn>(), Projectile.damage / 2, 0, Projectile.owner, ShootSpeed.ToRotation());
				}
			}
		}
	}
}