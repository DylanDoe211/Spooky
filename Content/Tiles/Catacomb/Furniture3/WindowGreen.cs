using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Audio;
using ReLogic.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

using Spooky.Core;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
    public class WindowGreen : ModTile
    {
        private static Asset<Texture2D> GlowTexture;
        private static Asset<Texture2D> LightTexture;

        public override void SetStaticDefaults()
        {
			Main.tileFrameImportant[Type] = true;
			Main.tileLavaDeath[Type] = true;
			Main.tileWaterDeath[Type] = false;
            Main.tileLighted[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.Width = 5;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.Origin = new Point16(2, 3);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16 };
			TileObjectData.addTile(Type);
			AddMapEntry(new Color(170, 226, 104));
            HitSound = SoundID.Dig;
            DustType = -1;
		}

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) 
		{
			float divide = 250f;

			r = 170f / divide;
			g = 226f / divide;
			b = 104f / divide;
		}

        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
		{
            LightTexture ??= ModContent.Request<Texture2D>("Spooky/Effects/GodrayEffect");

            Tile tile = Framing.GetTileSafely(i, j);
			if (tile.TileFrameX == 36 && tile.TileFrameY == 36)
			{
                Vector2 pos = TileGlobal.TileCustomPosition(i, j, TileGlobal.TileOffset);
                Vector2 frameOrigin = new Vector2(LightTexture.Width() / 2f, LightTexture.Height() / 2f);

                float off = (float)Math.Sin(Main.GlobalTimeWrappedHourly) * 0.05f;
                float off2 = (float)Math.Cos(Main.GlobalTimeWrappedHourly) * 0.05f;

                Vector2 scale = new Vector2(0.6f, 1.3f + off);

                Main.spriteBatch.Draw(LightTexture.Value, pos + new Vector2(8, 38f), LightTexture.Frame(),
                new Color(170, 226, 104, 0) * (0.18f + off), 0f, frameOrigin, scale * 1.5f, 0, 0);
                Main.spriteBatch.Draw(LightTexture.Value, pos + new Vector2(8, 38f), LightTexture.Frame(),
                new Color(170, 226, 104, 0) * (0.18f + off2), 0f, frameOrigin, scale * 1.5f, SpriteEffects.FlipHorizontally, 0);
			}
		}

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            GlowTexture ??= ModContent.Request<Texture2D>(Texture + "Glow");

            Tile tile = Framing.GetTileSafely(i, j);
            if (tile.TileFrameX == 36 && tile.TileFrameY == 36)
			{
			    Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.CustomNonSolid);
            }

            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange, Main.offScreenRange);
            int yOffset = TileObjectData.GetTileData(tile).DrawYOffset;
            spriteBatch.Draw(GlowTexture.Value, new Vector2(i * 16, j * 16 + yOffset) - Main.screenPosition + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, 16), Color.White);

			return true;
        }
    }
}