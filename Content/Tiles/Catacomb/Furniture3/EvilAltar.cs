using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.GameContent.ObjectInteractions;
using Terraria.Localization;
using Terraria.DataStructures;
using Terraria.Enums;
using ReLogic.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

using Spooky.Core;
using Spooky.Content.Items.Catacomb.Misc;

namespace Spooky.Content.Tiles.Catacomb.Furniture3
{
	public class EvilAltar : ModTile
	{
        public const int FrameWidth = 18 * 4;
		public const int FrameHeight = 18 * 2;
		public const int HorizontalFrames = 1;
		public const int VerticalFrames = 1;

        private Asset<Texture2D> HornTexture;

		public override void Load() 
        {
			HornTexture = ModContent.Request<Texture2D>("Spooky/Content/Items/Catacomb/Misc/EvilHorn");
		}

		public override void Unload() 
        {
			HornTexture = null;
		}

		public override void SetStaticDefaults() 
        {
			Main.tileFrameImportant[Type] = true;
			Main.tileLighted[Type] = true;
			TileID.Sets.HasOutlines[Type] = true;
			TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
			TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.Origin = new Point16(2, 1);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
			TileObjectData.addTile(Type);
			AddMapEntry(new Color(255, 0, 0));
		}

		public override bool CanExplode(int i, int j)
		{
			return false;
		}

        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
			return false;
        }

        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
		{
			noBreak = true;
			return true;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (tile.TileFrameX < 18)
            {
                float divide = 300f;

                r = 255f / divide;
                g = 0f / divide;
                b = 0f / divide;
            }
        }

		public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) 
        {
            return true;
        }

		public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<EvilHorn>();
        }

		public override bool RightClick(int i, int j)
        {
			Tile tile = Framing.GetTileSafely(i, j);

			if (tile.TileFrameX < 72)
			{
				int left = i - tile.TileFrameX / 18 % 4;
				int top = j - tile.TileFrameY / 18 % 2;

				for (int x = left; x < left + 4; x++)
				{
					for (int y = top; y < top + 2; y++)
					{
						Tile CheckTile = Framing.GetTileSafely(x, y);
						CheckTile.TileFrameX += 72;
					}
				}

				if (Main.netMode != NetmodeID.SinglePlayer)
				{
					NetMessage.SendTileSquare(-1, left, top, 6);
				}

				int newItem = Item.NewItem(Main.LocalPlayer.GetSource_DropAsItem(), Main.LocalPlayer.Hitbox, ModContent.ItemType<EvilHorn>());
				if (Main.netMode != NetmodeID.SinglePlayer)
					NetMessage.SendData(MessageID.SyncItem, -1, -1, null, newItem, 1f);
			}

            return true;
        }

		public override bool CreateDust(int i, int j, ref int type) 
        {
			return false;
		}

		public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY) 
        {
			tileFrameX %= FrameWidth;
			tileFrameY %= FrameHeight * 2;
		}

		public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData) 
		{
			if (drawData.tileFrameX == 0 && drawData.tileFrameY == 0) 
			{
				Main.instance.TilesRenderer.AddSpecialPoint(i, j, Terraria.GameContent.Drawing.TileDrawing.TileCounterType.CustomNonSolid);
			}
		}

		public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch) 
		{
			// Take the tile, check if it actually exists
			Point p = new Point(i, j);
			Tile tile = Main.tile[p.X, p.Y];
			if (!tile.HasTile || tile.TileFrameX >= 72) 
			{
				return;
			}

			// Get the initial draw parameters
			Texture2D texture = HornTexture.Value;

			int frameY = tile.TileFrameX / FrameWidth; // Picks the frame on the sheet based on the placeStyle of the item
			Rectangle frame = texture.Frame(HorizontalFrames, VerticalFrames, 0, frameY);

			Vector2 origin = frame.Size() / 2f;
			Vector2 worldPos = p.ToWorldCoordinates(30f, 15f);

			Color color = Lighting.GetColor(p.X, p.Y);

			// Some math magic to make it smoothly move up and down over time
			const float TwoPi = (float)Math.PI * 2f;
			float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 5f);
			Vector2 drawPos = worldPos - Main.screenPosition + new Vector2(0f, -40f) + new Vector2(0f, offset * 4f);

			float outlineScale = 1f + (offset / 5);
			outlineScale = Math.Max(1f, outlineScale);

			// Draw the periodic glow effect
			for (int k = 0; k < 4; k++)
			{
				Vector2 outlineOffset = k switch
				{
					1 => new(0, -2),
					2 => new(2, 0),
					3 => new(0, 2),
					_ => new(-2, 0)
				};

				spriteBatch.Draw(DrawUtils.ColorSolid(HornTexture.Value, Color.White), drawPos + outlineOffset, 
				frame, Color.Red * 0.65f, 0f, origin, outlineScale, SpriteEffects.None, 0f);
			}

			// Draw the main texture
			spriteBatch.Draw(texture, drawPos, frame, color, 0f, origin, 1f, SpriteEffects.None, 0f);
		}
	}
}