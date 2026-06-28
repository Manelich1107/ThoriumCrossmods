using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class FurnitureChandelier : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
		TileObjectData.newTile.Origin = new Point16(1, 0);
		TileObjectData.newTile.AnchorTop = new AnchorData((AnchorType)9, 1, 1);
		TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.Width = 3;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.StyleWrapLimit = 111;
		TileObjectData.newTile.StyleLineSkip = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(235, 166, 135), Language.GetText("MapObject.Chandelier"));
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
			switch (((Tile)(ref tile)).TileFrameY / 54)
			{
			case 0:
				r = 0.5f;
				g = 0.7f;
				b = 1.1f;
				break;
			case 1:
				r = 0.9f;
				g = 0.9f;
				b = 0.9f;
				break;
			case 2:
				r = 0.4f;
				g = 0.7f;
				b = 1.1f;
				break;
			case 3:
				r = 1f;
				g = 0.6f;
				b = 0.5f;
				break;
			case 4:
				r = 0.8f;
				g = 0.8f;
				b = 1.1f;
				break;
			case 5:
				r = 0.85f;
				g = 0.35f;
				b = 0.35f;
				break;
			case 6:
				r = 0.75f;
				g = 0.6f;
				b = 0.5f;
				break;
			case 7:
				r = 0.75f;
				g = 0.75f;
				b = 0.6f;
				break;
			case 8:
				r = 0.55f;
				g = 0.35f;
				b = 0.8f;
				break;
			case 9:
				r = 0.75f;
				g = 0.35f;
				b = 0.65f;
				break;
			case 10:
				r = 0.45f;
				g = 0.55f;
				b = 0.25f;
				break;
			case 11:
				r = 0.3f;
				g = 0.8f;
				b = 1f;
				break;
			case 12:
				r = 0.5f;
				g = 0.2f;
				b = 0.2f;
				break;
			case 13:
				r = 0.35f;
				g = 0.5f;
				b = 0.35f;
				break;
			case 14:
				r = 0.65f;
				g = 0.5f;
				b = 0.5f;
				break;
			case 15:
				r = 0.8f;
				g = 0.65f;
				b = 0.6f;
				break;
			case 16:
				r = 0.6f;
				g = 0.45f;
				b = 0.45f;
				break;
			case 17:
				r = 0.55f;
				g = 0.8f;
				b = 0.6f;
				break;
			case 18:
				r = 0.8f;
				g = 0.4f;
				b = 0.65f;
				break;
			case 19:
				r = 0.7f;
				g = 0.7f;
				b = 0.5f;
				break;
			case 20:
				r = 0.65f;
				g = 0.5f;
				b = 0.45f;
				break;
			}
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (!TileDrawing.IsVisible(tile) || ((Tile)(ref tile)).TileFrameX >= 54)
		{
			return;
		}
		Vector2 zero = (Vector2)(Main.drawToScreen ? Vector2.Zero : new Vector2((float)Main.offScreenRange, (float)Main.offScreenRange));
		Vector2 basePosition = new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y)) + zero;
		int height = 16;
		if (((Tile)(ref tile)).TileFrameY / 54 == 20)
		{
			ulong seed = Main.TileFrameSeed ^ (ulong)(((long)i << 32) | (uint)j);
			for (int k = 0; k < 7; k++)
			{
				float offsetX = (float)Utils.RandomInt(ref seed, -10, 11) * 0.15f;
				float offsetY = (float)Utils.RandomInt(ref seed, -10, 1) * 0.35f;
				Vector2 flamePos = basePosition + new Vector2(offsetX, offsetY);
				spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Flame", (AssetRequestMode)2).Value, flamePos, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, height), new Color(100, 100, 100, 0));
			}
		}
		else
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, basePosition, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, height), Color.White, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void EmitParticles(int i, int j, Tile tileCache, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (!Utils.NextBool(Main.rand, 40) || tileFrameX >= 54)
		{
			return;
		}
		int num = tileFrameY / 18 % 3;
		int tileColumn = tileFrameX / 18 % 3;
		if (num == 1 && tileColumn != 1)
		{
			int dustChoice = ((tileFrameY / 54 != 20) ? (-1) : 6);
			if (dustChoice != -1)
			{
				Dust obj = Dust.NewDustDirect(new Vector2((float)(i * 16), (float)(j * 16 + 2)), 14, 6, dustChoice, 0f, 0f, 100, default(Color), 1f);
				obj.noGravity = Utils.NextBool(Main.rand, 3);
				obj.velocity *= 0.3f;
				obj.velocity.Y -= 1.5f;
			}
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
