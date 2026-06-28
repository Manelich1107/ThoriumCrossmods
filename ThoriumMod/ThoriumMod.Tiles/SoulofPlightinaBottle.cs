using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class SoulofPlightinaBottle : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(572, 0, 0));
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AnimationFrameHeight = 36;
		((ModTile)this).AddMapEntry(new Color(255, 180, 180), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.SoulofPlightinaBottle>()).DisplayName);
		((ModTile)this).AdjTiles = new int[1] { 4 };
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsTorch);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = 0;
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		TileObjectData data = TileObjectData.GetTileData(tile);
		int num = i - ((Tile)(ref tile)).TileFrameX / 18 % data.Width;
		int topLeftY = j - ((Tile)(ref tile)).TileFrameY / 18 % data.Height;
		if (WorldGen.IsBelowANonHammeredPlatform(num, topLeftY))
		{
			offsetY -= 8;
		}
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		if (++frameCounter >= 6)
		{
			frameCounter = 0;
			if (++frame >= 4)
			{
				frame = 0;
			}
		}
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.75f;
		g = 0.6f;
		b = 0.5f;
	}
}
