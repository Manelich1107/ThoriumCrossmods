using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.SummonItems;

namespace ThoriumMod.Tiles;

public class LivingLeafBush : LivingLeafBushBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ModTile)this).AddMapEntry(LivingLeafBushBase.MapColor, ((ModBlockType)this).CreateMapEntryName());
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		yield return new Item(ModContent.ItemType<LivingLeaf>(), Main.rand.Next(5, 11), 0);
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref val)).TileFrameX / 36;
		if ((uint)style > 5u && (uint)(style - 6) <= 2u)
		{
			yield return new Item(ModContent.ItemType<LivingWoodSap>(), 1, 0);
		}
	}
}
