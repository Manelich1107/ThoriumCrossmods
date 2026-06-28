using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class TrueArenaMastersBrazier : ArenaMastersBrazier
{
	public override LocalizedText GetMapEntry()
	{
		return ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.TrueArenaMastersBrazier>()).DisplayName;
	}

	public override void BonusNearbyEffects()
	{
		Main.SceneMetrics.HasCatBast = true;
	}
}
