using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

public class LeechBolt : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.mana = 6;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 12;
		isHealer = true;
		healDisplay = true;
		healType = HealType.LifeSteal;
		healAmount = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 16, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LeechBoltPro>();
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.knockBack = 0.25f;
	}
}
