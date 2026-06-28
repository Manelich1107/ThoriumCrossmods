using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Depths;

[LegacyName(new string[] { "BrackMud" })]
public class BrackishClump : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ExtractinatorMode[((ModItem)this).Item.type] = ((ModItem)this).Item.type;
		((ModItem)this).Item.ResearchUnlockCount = 200;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<BrackishClumpTile>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void ExtractinatorUse(int extractinatorBlockType, ref int resultType, ref int resultStack)
	{
		if (!new List<int> { 71, 72, 999, 12, 699, 11, 700, 14, 701 }.Contains(resultType))
		{
			return;
		}
		int choice = Main.rand.Next(100);
		if (choice >= 30)
		{
			return;
		}
		resultStack = 1;
		if (choice < 15)
		{
			resultType = ((!NPC.downedBoss2) ? ModContent.ItemType<MarineBlock>() : ((choice < 5) ? ModContent.ItemType<MarineBlock>() : ModContent.ItemType<Aquaite>()));
			for (int i = 2; i <= 6; i++)
			{
				if (Utils.NextBool(Main.rand, 10 * i))
				{
					resultStack += Main.rand.Next(i);
				}
			}
			return;
		}
		resultType = ModContent.ItemType<MarineKelp>();
		for (int j = 0; j < 4; j++)
		{
			if (!Utils.NextBool(Main.rand, 3))
			{
				resultStack += Main.rand.Next(3);
			}
		}
	}
}
