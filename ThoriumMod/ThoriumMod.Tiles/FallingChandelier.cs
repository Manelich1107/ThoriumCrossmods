using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Tiles;

public class FallingChandelier : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileCut[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
		TileObjectData.newTile.AnchorTop = new AnchorData((AnchorType)9, 1, 1);
		TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
		TileObjectData.newTile.Origin = new Point16(1, 0);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModBlockType)this).DustType = -1;
	}

	public override bool CanPlace(int i, int j)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int startX = i - 1;
		for (int y = 0; y < 3; y++)
		{
			for (int x = 0; x < 3; x++)
			{
				int xx = startX + x;
				int yy = j + y;
				if (WorldGen.InWorld(xx, yy, 0))
				{
					Tile tile = Framing.GetTileSafely(xx, yy);
					if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == ((ModBlockType)this).Type)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public override bool IsTileDangerous(int i, int j, Player player)
	{
		return true;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.75f;
		g = 0.6f;
		b = 0.4f;
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile))
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 16;
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, height), new Color(255, 255, 255, 0), 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		if (!WorldGen.gen && Main.netMode != 1)
		{
			Projectile.NewProjectile(WorldGen.GetItemSource_FromTileBreak(i, j), ((float)i + 1.5f) * 16f, ((float)j + 1.5f) * 16f, 0f, 3.5f, ModContent.ProjectileType<FallingChandelierPro>(), 75, 10f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
