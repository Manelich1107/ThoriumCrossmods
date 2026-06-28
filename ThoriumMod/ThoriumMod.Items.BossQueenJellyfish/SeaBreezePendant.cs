using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossQueenJellyfish;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SeaBreezePendant : ModItem
{
	public static readonly int BreathEffectiveness = 50;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2]
	{
		BreathEffectiveness,
		AquaticAptitude.Damage
	});

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.expert = true;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		player.accFlipper = true;
		player.breathEffectiveness += (float)BreathEffectiveness / 100f;
		if (((Entity)player).wet || player.GetThoriumPlayer().oldDrownedDoubloon)
		{
			player.AddBuff(ModContent.BuffType<AquaticAptitude>(), 2, true, false);
		}
	}
}
