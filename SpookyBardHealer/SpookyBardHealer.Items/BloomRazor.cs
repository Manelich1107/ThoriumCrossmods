using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace SpookyBardHealer.Items;

public class BloomRazor : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 97;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.value = Item.buyPrice(0, 25, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.knockBack = 7f;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.BloomRazor>();
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}
}
