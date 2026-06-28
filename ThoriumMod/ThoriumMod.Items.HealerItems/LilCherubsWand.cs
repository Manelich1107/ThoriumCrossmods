using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "AngelStaff" })]
public class LilCherubsWand : ShoulderGuardianItemBase
{
	public override int GuardianBuff => ModContent.BuffType<LilCherubsWandBuff>();

	public override int GuardianProj => ModContent.ProjectileType<LilCherubsWandPro>();

	public override void SafeSetDefaults()
	{
		healDisplay = true;
		healType = HealType.Ally;
		healBonusMax = 5;
		((ModItem)this).Item.mana = 50;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 5;
	}
}
