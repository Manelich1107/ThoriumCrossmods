using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class PlateSlabTile : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileBlendAll[((ModBlockType)this).Type] = true;
		Main.tileLargeFrames[((ModBlockType)this).Type] = 1;
		Sets.ForcedDirtMerging[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 11;
		((ModBlockType)this).HitSound = SoundID.NPCDeath3;
		((ModTile)this).AddMapEntry(new Color(7, 7, 7), (LocalizedText)null);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.55f;
		g = 0.2f;
		b = 0.2f;
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (!TileDrawing.IsVisible(tile))
		{
			return;
		}
		Vector2 zero = default(Vector2);
		((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
		if (Main.drawToScreen)
		{
			zero = Vector2.Zero;
		}
		Texture2D texture2D = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value;
		Color color = Color.White;
		short tileFrameX = ((Tile)(ref tile)).TileFrameX;
		short tileFrameY = ((Tile)(ref tile)).TileFrameY;
		int tileWidth = default(int);
		int tileHeight = default(int);
		int tileTop = default(int);
		int halfBrickHeight = default(int);
		int addFrX = default(int);
		int addFrY = default(int);
		SpriteEffects tileSpriteEffect = default(SpriteEffects);
		Texture2D val = default(Texture2D);
		Rectangle val2 = default(Rectangle);
		Color val3 = default(Color);
		Main.instance.TilesRenderer.GetTileDrawData(i, j, tile, ((Tile)(ref tile)).TileType, ref tileFrameX, ref tileFrameY, ref tileWidth, ref tileHeight, ref tileTop, ref halfBrickHeight, ref addFrX, ref addFrY, ref tileSpriteEffect, ref val, ref val2, ref val3);
		float drawX = (float)(i * 16 - (int)Main.screenPosition.X) - ((float)tileWidth - 16f) / 2f;
		int drawY = j * 16 - (int)Main.screenPosition.Y;
		Vector2 drawPos = new Vector2(drawX, (float)(drawY + tileTop + halfBrickHeight)) + zero;
		if ((int)((Tile)(ref tile)).Slope == 0 && !((Tile)(ref tile)).IsHalfBlock)
		{
			spriteBatch.Draw(texture2D, drawPos, (Rectangle?)new Rectangle(tileFrameX + addFrX, tileFrameY + addFrY, tileWidth, tileHeight), color, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
			return;
		}
		if (((Tile)(ref tile)).IsHalfBlock)
		{
			spriteBatch.Draw(texture2D, new Vector2(drawX, (float)(drawY + 10)) + zero, (Rectangle?)new Rectangle(tileFrameX + addFrX, tileFrameY + addFrY + 10, tileWidth, 6), color, 0f, Vector2.Zero, 1f, tileSpriteEffect, 0f);
			return;
		}
		byte b = (byte)((Tile)(ref tile)).Slope;
		Rectangle frame = default(Rectangle);
		for (int k = 0; k < 8; k++)
		{
			int k2 = k << 1;
			((Rectangle)(ref frame))._002Ector(tileFrameX + addFrX, tileFrameY + addFrY + k * 2, k2, 2);
			int xOff = 0;
			switch (b)
			{
			case 2:
				frame.X = 16 - k2;
				xOff = 16 - k2;
				break;
			case 3:
				frame.Width = 16 - k2;
				break;
			case 4:
				frame.Width = 14 - k2;
				frame.X = k2 + 2;
				xOff = k2 + 2;
				break;
			}
			spriteBatch.Draw(texture2D, new Vector2(drawX + (float)xOff, (float)(drawY + k * 2)) + zero, (Rectangle?)frame, color, 0f, Vector2.Zero, 1f, tileSpriteEffect, 0f);
		}
	}
}
