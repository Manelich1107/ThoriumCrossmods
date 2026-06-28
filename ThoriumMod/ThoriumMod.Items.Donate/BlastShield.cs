using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BlastShield : ThoriumItem
{
	public static readonly int DamageReduction = 10;

	public static readonly int Period = 3;

	public static readonly int BaseDamage = 20;

	public static readonly int ScalingDamage = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { DamageReduction, Period });

	public override void SetDefaults()
	{
		accDamage = $"{BaseDamage} basic damage";
		accessoryType = AccessoryType.OmniShield;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.accessory = true;
	}

	public static int GetDamage(Player player, bool scalingOnly = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		int scalingDamage = ScalingDamage * DefenseStat.op_Implicit(player.statDefense);
		if (scalingOnly)
		{
			return scalingDamage;
		}
		return scalingDamage + BaseDamage;
	}

	public override void ModifyAccDamageTooltip(ref string value, string colorString)
	{
		value = $"{BaseDamage} (+[c/{colorString}:{GetDamage(Main.LocalPlayer, scalingOnly: true)}]) basic damage";
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.aggro += 300;
		player.noKnockback = true;
		thoriumPlayer.blastHurt = true;
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
	}
}
