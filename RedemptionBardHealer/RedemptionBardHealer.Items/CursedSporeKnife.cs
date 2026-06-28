using Microsoft.Xna.Framework;
using RedemptionBardHealer.Projectiles;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class CursedSporeKnife : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementItem",
				10,
				((ModItem)this).Item.type
			});
			mor.Call(new object[3]
			{
				"addElementItem",
				11,
				((ModItem)this).Item.type
			});
		}
	}

	public override void SetDefaults()
	{
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 12;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 44, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.knockBack = 2.5f;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.CursedSporeKnife>();
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}
}
