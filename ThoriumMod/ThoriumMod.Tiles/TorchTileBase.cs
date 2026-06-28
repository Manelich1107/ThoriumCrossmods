using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class TorchTileBase : ModTile
{
	public virtual bool IsWaterTorch => false;

	public sealed override void SetStaticDefaults()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = false;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileNoFail[((ModBlockType)this).Type] = true;
		Main.tileWaterDeath[((ModBlockType)this).Type] = !IsWaterTorch;
		Sets.FramesOnKillWall[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.DisableSmartInteract[((ModBlockType)this).Type] = true;
		Sets.Torch[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.StyleTorch);
		if (IsWaterTorch)
		{
			TileObjectData.newTile.WaterDeath = false;
			TileObjectData.newTile.WaterPlacement = (LiquidPlacement)0;
		}
		TileObjectData.newTile.AnchorBottom = new AnchorData((AnchorType)9, TileObjectData.newTile.Width, 0);
		TileObjectData.newAlternate.CopyFrom(TileObjectData.StyleTorch);
		if (IsWaterTorch)
		{
			TileObjectData.newAlternate.WaterDeath = false;
			TileObjectData.newAlternate.WaterPlacement = (LiquidPlacement)0;
		}
		TileObjectData.newAlternate.AnchorLeft = new AnchorData((AnchorType)57, TileObjectData.newTile.Height, 0);
		TileObjectData.newAlternate.AnchorAlternateTiles = new int[7] { 124, 561, 574, 575, 576, 577, 578 };
		TileObjectData.addAlternate(1);
		TileObjectData.newAlternate.CopyFrom(TileObjectData.StyleTorch);
		if (IsWaterTorch)
		{
			TileObjectData.newAlternate.WaterDeath = false;
			TileObjectData.newAlternate.WaterPlacement = (LiquidPlacement)0;
		}
		TileObjectData.newAlternate.AnchorRight = new AnchorData((AnchorType)57, TileObjectData.newTile.Height, 0);
		TileObjectData.newAlternate.AnchorAlternateTiles = new int[7] { 124, 561, 574, 575, 576, 577, 578 };
		TileObjectData.addAlternate(2);
		TileObjectData.newAlternate.CopyFrom(TileObjectData.StyleTorch);
		if (IsWaterTorch)
		{
			TileObjectData.newAlternate.WaterDeath = false;
			TileObjectData.newAlternate.WaterPlacement = (LiquidPlacement)0;
		}
		TileObjectData.newAlternate.AnchorWall = true;
		TileObjectData.addAlternate(0);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsTorch);
		((ModTile)this).AddMapEntry(new Color(253, 221, 3), Lang.GetItemName(8));
		((ModTile)this).AdjTiles = new int[1] { 4 };
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override bool CanPlace(int i, int j)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (IsWaterTorch)
		{
			return true;
		}
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return ((Tile)(ref val)).LiquidAmount == 0;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Main.LocalPlayer;
		localPlayer.noThrow = 2;
		localPlayer.cursorItemIconEnabled = true;
		int style = TileObjectData.GetTileStyle(((Tilemap)(ref Main.tile))[i, j]);
		localPlayer.cursorItemIconID = TileLoader.GetItemDropFromTypeAndStyle((int)((ModBlockType)this).Type, style);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = Main.rand.Next(1, 3);
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		offsetY = 0;
		if (WorldGen.SolidTile(i, j - 1, false))
		{
			offsetY = 4;
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (TileDrawing.IsVisible(((Tilemap)(ref Main.tile))[i, j]))
		{
			ulong randSeed = Main.TileFrameSeed ^ (ulong)(((long)j << 32) | i);
			Color color = default(Color);
			((Color)(ref color))._002Ector(100, 100, 100, 0);
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			short frameX = ((Tile)(ref val)).TileFrameX;
			val = ((Tilemap)(ref Main.tile))[i, j];
			short frameY = ((Tile)(ref val)).TileFrameY;
			int width = 20;
			int offsetY = 0;
			int height = 20;
			TileLoader.SetDrawPositions(i, j, ref width, ref offsetY, ref height, ref frameX, ref frameY);
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			Texture2D texture2D = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Flame", (AssetRequestMode)2).Value;
			for (int k = 0; k < 7; k++)
			{
				float x = (float)Utils.RandomInt(ref randSeed, -10, 11) * 0.15f;
				float y = (float)Utils.RandomInt(ref randSeed, -10, 1) * 0.35f;
				spriteBatch.Draw(texture2D, new Vector2((float)(i * 16 - (int)Main.screenPosition.X) - ((float)width - 16f) / 2f + x, (float)(j * 16 - (int)Main.screenPosition.Y + offsetY) + y) + zero, (Rectangle?)new Rectangle((int)frameX, (int)frameY, width, height), color, 0f, default(Vector2), 1f, (SpriteEffects)0, 0f);
			}
		}
	}
}
