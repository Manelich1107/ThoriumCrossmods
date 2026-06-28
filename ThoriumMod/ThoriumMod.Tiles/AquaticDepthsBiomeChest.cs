using Terraria;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

public class AquaticDepthsBiomeChest : ChestTileBase
{
	public override int PlacedItemType => ModContent.ItemType<global::ThoriumMod.Items.Depths.AquaticDepthsBiomeChest>();

	public override int KeyItemType => ModContent.ItemType<AquaticDepthsBiomeKey>();

	public override void SafeSetStaticDefaults()
	{
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 1200;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 500;
		((ModBlockType)this).DustType = 59;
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
