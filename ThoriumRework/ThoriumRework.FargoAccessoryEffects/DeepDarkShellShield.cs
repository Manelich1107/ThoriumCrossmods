using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class DeepDarkShellShield : AccessoryEffect
{
	public override Header ToggleHeader => (Header)(object)Header.GetHeader<CrystallizedFinality>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.DeepDarkShellShield>();

	public override void PostUpdateEquips(Player player)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int metalShield = PlayerHelper.GetThoriumPlayer(player).MetalShieldMax;
		player.statDefense += metalShield;
		player.statLifeMax2 += metalShield;
		player.endurance += 0.01f * (float)metalShield;
	}
}
