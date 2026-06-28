using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class MarkedGraveTile : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(109, 255, 255), ((ModBlockType)this).CreateMapEntryName());
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<SpiritsGrace>(), Array.Empty<int>());
		((ModBlockType)this).DustType = 1;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.1f;
		g = 0.2f;
		b = 0.35f;
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile))
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = ((((Tile)(ref tile)).TileFrameY == 36) ? 18 : 16);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, height), new Color(255, 255, 255, 100) * 0.75f, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void MouseOver(int i, int j)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.cursorItemIconID = ModContent.ItemType<SpiritsGrace>();
		localPlayer.noThrow = 2;
		localPlayer.cursorItemIconText = "";
		localPlayer.cursorItemIconEnabled = true;
	}

	public override bool RightClick(int i, int j)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		WorldGen.KillTile(i, j, false, false, false);
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		if (!((Tile)(ref val)).HasTile && Main.netMode != 0)
		{
			NetMessage.SendData(17, -1, -1, (NetworkText)null, 0, (float)i, (float)j, 0f, 0, 0, 0);
		}
		return true;
	}
}
