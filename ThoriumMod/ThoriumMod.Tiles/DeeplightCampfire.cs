using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class DeeplightCampfire : ModTile
{
	public const int FrameCount = 9;

	public override void SetStaticDefaults()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.InteractibleByNPCs[((ModBlockType)this).Type] = true;
		Sets.Campfire[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.newTile.StyleLineSkip = 9;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(254, 121, 2), Lang.GetItemName(966));
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 215 };
		((ModTile)this).AnimationFrameHeight = 36;
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frame = Main.tileFrame[215];
		frameCounter = Main.tileFrameCounter[215];
	}

	public override void NearbyEffects(int i, int j, bool closer)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (!closer && ((Tile)(ref tile)).TileFrameY < ((ModTile)this).AnimationFrameHeight)
		{
			Main.SceneMetrics.HasCampfire = true;
		}
	}

	public override void AnimateIndividualTile(int type, int i, int j, ref int frameXOffset, ref int frameYOffset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameY < ((ModTile)this).AnimationFrameHeight)
		{
			frameYOffset = Main.tileFrame[((ModBlockType)this).Type] * ((ModTile)this).AnimationFrameHeight;
		}
		else
		{
			frameYOffset = 7 * ((ModTile)this).AnimationFrameHeight;
		}
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameY < ((ModTile)this).AnimationFrameHeight)
		{
			r = 0.325f + (float)Main.DiscoR * 0.0005f;
			g = 0.425f + (float)Main.DiscoR * 0.0005f;
			b = 0.55f + (float)Main.DiscoR * 0.0005f;
		}
	}

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameY < ((ModTile)this).AnimationFrameHeight && ((Tile)(ref tile)).TileFrameY == 0)
		{
			TileHelper.CampfireSmoke(i, j);
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile) && ((Tile)(ref tile)).TileFrameY < ((ModTile)this).AnimationFrameHeight)
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 16;
			int offsetX = 0;
			int offsetY = 0;
			TileLoader.SetAnimationFrame((int)((ModBlockType)this).Type, i, j, ref offsetX, ref offsetY);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + 2)) + zero, (Rectangle?)new Rectangle(((Tile)(ref tile)).TileFrameX + offsetX, ((Tile)(ref tile)).TileFrameY + offsetY, 16, height), new Color(255, 255, 255, 100) * 0.75f, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void MouseOver(int i, int j)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.noThrow = 2;
		localPlayer.cursorItemIconEnabled = true;
		localPlayer.cursorItemIconID = ModContent.ItemType<global::ThoriumMod.Items.Placeable.DeeplightCampfire>();
	}

	public override bool RightClick(int i, int j)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)new Vector2((float)(i * 16), (float)(j * 16)), (SoundUpdateCallback)null);
		((ModTile)this).HitWire(i, j);
		return true;
	}

	public override void HitWire(int i, int j)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int x = i - ((Tile)(ref val)).TileFrameX / 18 % 3;
		val = ((Tilemap)(ref Main.tile))[i, j];
		int y = j - ((Tile)(ref val)).TileFrameY / 18 % 2;
		int change = ((ModTile)this).AnimationFrameHeight;
		val = ((Tilemap)(ref Main.tile))[x, y];
		if (((Tile)(ref val)).TileFrameY >= ((ModTile)this).AnimationFrameHeight)
		{
			change = -((ModTile)this).AnimationFrameHeight;
		}
		for (int l = x; l < x + 3; l++)
		{
			for (int m = y; m < y + 2; m++)
			{
				Tile tile = Framing.GetTileSafely(l, m);
				if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == ((ModBlockType)this).Type)
				{
					((Tile)(ref tile)).TileFrameY = (short)(((Tile)(ref tile)).TileFrameY + change);
				}
			}
		}
		if (Wiring.running)
		{
			Wiring.SkipWire(x, y);
			Wiring.SkipWire(x, y + 1);
			Wiring.SkipWire(x + 1, y);
			Wiring.SkipWire(x + 1, y + 1);
			Wiring.SkipWire(x + 2, y);
			Wiring.SkipWire(x + 2, y + 1);
		}
		NetMessage.SendTileSquare(-1, x + 1, y, 3, (TileChangeType)0);
	}
}
