using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using SOTS.Items.Wings;
using SOTSBardHealer.FargoAccessoryEffects;
using Terraria;
using Terraria.ModLoader;

namespace SOTSBardHealer;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class WingFixFargo : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("FargowiltasSouls");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "FargowiltasSouls")
		{
			ModItem modItem2 = item.ModItem;
			if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "FlightMasterySoul"))
			{
				ModItem modItem3 = item.ModItem;
				return ((modItem3 != null) ? ((ModType)modItem3).Name : null) == "EternitySoul";
			}
			return true;
		}
		return false;
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		AccessoryEffectLoader.AddEffect<GildedBladeWingsFlight>(player, item);
		if (AccessoryEffectLoader.HasEffect<GildedBladeWingsFlight>(player))
		{
			MachinaBoosterPlayer modPlayer = player.GetModPlayer<MachinaBoosterPlayer>();
			modPlayer.canCreativeFlight = (modPlayer.CreativeFlightTier2 = true);
			if (modPlayer.creativeFlight)
			{
				player.GetModPlayer<AccessoryEffectPlayer>().ActiveEffects[((AccessoryEffect)ModContent.GetInstance<FlightMasteryGravity>()).Index] = false;
			}
		}
	}
}
