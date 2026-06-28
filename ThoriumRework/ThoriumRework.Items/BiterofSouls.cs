using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class BiterofSouls : NeedleItemBase
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.knockBack = 2.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.BiterofSouls>();
		((ModItem)this).Item.shootSpeed = 16f;
	}
}
