using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class PlateMonitor : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.FramesOnKillWall[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(235, 166, 135), (LocalizedText)null);
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 4 };
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsTorch);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX < 54)
		{
			r = 0.85f;
			g = 0.35f;
			b = 0.35f;
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile) && ((Tile)(ref tile)).TileFrameX < 54)
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 16;
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, height), Color.White, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void HitWire(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int width = 3;
		int height = 3;
		int x = i - ((Tile)(ref tile)).TileFrameX / 18 % width;
		int y = j - ((Tile)(ref tile)).TileFrameY / 18 % height;
		for (int l = x; l < x + width; l++)
		{
			for (int m = y; m < y + height; m++)
			{
				Tile checkTile = Framing.GetTileSafely(l, m);
				if (((Tile)(ref checkTile)).HasTile && ((Tile)(ref checkTile)).TileType == ((ModBlockType)this).Type)
				{
					if (((Tile)(ref checkTile)).TileFrameX != 108)
					{
						((Tile)(ref checkTile)).TileFrameX += 54;
					}
					if (((Tile)(ref checkTile)).TileFrameX >= 108)
					{
						((Tile)(ref checkTile)).TileFrameX -= 108;
					}
				}
				if (Wiring.running)
				{
					Wiring.SkipWire(l, m);
				}
			}
		}
		int w2 = width / 2;
		int h2 = height / 2;
		NetMessage.SendTileSquare(-1, x + w2 - 1, y + h2, 1 + w2 + h2, (TileChangeType)0);
	}
}
