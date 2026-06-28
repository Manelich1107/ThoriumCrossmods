using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossGraniteEnergyStorm;

public class ShockAbsorber : BardItem
{
	public static readonly int InspirationRegeneration = 10;

	public static readonly int Capacity = 1000;

	public static readonly int Damage = 15;

	public static readonly int DurationIncreaseSeconds = 3;

	public static readonly int DamageStep = 100;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { InspirationRegeneration, Capacity, Damage, DurationIncreaseSeconds, DamageStep });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
		thoriumPlayer.accShockAbsorber.Set(((ModItem)this).Item);
	}
}
