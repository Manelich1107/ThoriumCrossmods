using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class LargeCoral : LargeCoralBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ModTile)this).AddMapEntry(LargeCoralBase.MapColor, ((ModBlockType)this).CreateMapEntryName());
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		yield return new Item(275, Main.rand.Next(3, 7), 0);
		if (Utils.NextFloat(Main.rand) <= 0.05f)
		{
			yield return new Item(ModContent.ItemType<FishEgg>(), 1, 0);
		}
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX > 180)
		{
			r = 0.1f;
			g = 0.2f;
			b = 0.2f;
		}
		else if (((Tile)(ref tile)).TileFrameX > 144)
		{
			r = 0.12f;
			g = 0.2f;
			b = 0.1f;
		}
		else if (((Tile)(ref tile)).TileFrameX > 108)
		{
			r = 0.1f;
			g = 0.12f;
			b = 0.2f;
		}
		else if (((Tile)(ref tile)).TileFrameX > 72)
		{
			r = 0.12f;
			g = 0.12f;
			b = 0.1f;
		}
		else if (((Tile)(ref tile)).TileFrameX > 36)
		{
			r = 0.2f;
			g = 0.1f;
			b = 0.2f;
		}
		else
		{
			r = 0.2f;
			g = 0.12f;
			b = 0.1f;
		}
	}
}
