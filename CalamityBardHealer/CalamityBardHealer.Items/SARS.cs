using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Items;

public class SARS : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.crit = 12;
		((ModItem)this).Item.damage = 123;
		base.scytheSoulCharge = 3;
		((Entity)((ModItem)this).Item).width = 74;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.scale = 1.25f;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.SARS>();
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}
}
