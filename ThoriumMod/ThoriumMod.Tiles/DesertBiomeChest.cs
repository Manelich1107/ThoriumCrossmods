using Terraria;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class DesertBiomeChest : ChestTileBase
{
	public override int PlacedItemType => ModContent.ItemType<global::ThoriumMod.Items.Misc.DesertBiomeChest>();

	public override int KeyItemType => 4714;

	public override void SafeSetStaticDefaults()
	{
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 1200;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 500;
		((ModBlockType)this).DustType = 189;
	}

	public override bool UnlockChest(int i, int j, ref short frameXAdjustment, ref int dustType, ref bool manual)
	{
		if (!NPC.downedPlantBoss)
		{
			return false;
		}
		AchievementsHelper.NotifyProgressionEvent(20);
		dustType = ((ModBlockType)this).DustType;
		return true;
	}
}
