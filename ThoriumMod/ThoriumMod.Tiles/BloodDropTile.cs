using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class BloodDropTile : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
		TileObjectData.newTile.Height = 1;
		TileObjectData.newTile.Width = 1;
		TileObjectData.newTile.CoordinateHeights = new int[1] { 16 };
		TileObjectData.newTile.AnchorTop = new AnchorData((AnchorType)128, TileObjectData.newTile.Width, 0);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(206, 0, 0), ((ModBlockType)this).CreateMapEntryName());
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = 0;
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		if (ChildSafety.Disabled)
		{
			EmitLiquidDrops(i, j);
		}
		return ((ModBlockType)this).PreDraw(i, j, spriteBatch);
	}

	public override bool CanDrop(int i, int j)
	{
		return false;
	}

	public void EmitLiquidDrops(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int x = i - ((Tile)(ref tile)).TileFrameX / 18;
		int y = j - ((Tile)(ref tile)).TileFrameY / 18;
		int spawnX = x * 16;
		int spawnY = y * 16;
		int chanceDenominator = 60;
		if (((Tile)(ref tile)).LiquidAmount != 0 || !Utils.NextBool(Main.rand, chanceDenominator))
		{
			return;
		}
		Rectangle thisGoreAtParticularFrame = default(Rectangle);
		((Rectangle)(ref thisGoreAtParticularFrame))._002Ector(x * 16, y * 16, 16, 16);
		thisGoreAtParticularFrame.X -= 34;
		thisGoreAtParticularFrame.Width += 68;
		thisGoreAtParticularFrame.Y -= 100;
		thisGoreAtParticularFrame.Height = 400;
		int goreType = ((ModType)this).Mod.Find<ModGore>("BloodDroplet").Type;
		Rectangle otherGoreRect = default(Rectangle);
		for (int k = 0; k < 600; k++)
		{
			Gore otherGore = Main.gore[k];
			if (otherGore.active && otherGore.type == goreType)
			{
				((Rectangle)(ref otherGoreRect))._002Ector((int)otherGore.position.X, (int)otherGore.position.Y, 16, 16);
				if (((Rectangle)(ref thisGoreAtParticularFrame)).Intersects(otherGoreRect))
				{
					return;
				}
			}
		}
		Gore obj = Gore.NewGoreDirect(WorldGen.GetItemSource_FromTileBreak(x, y), new Vector2((float)spawnX, (float)spawnY), Vector2.Zero, goreType, 1f);
		obj.velocity *= 0f;
	}
}
