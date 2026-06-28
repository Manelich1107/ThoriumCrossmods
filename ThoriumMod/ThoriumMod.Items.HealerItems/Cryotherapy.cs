using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

public class Cryotherapy : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		healType = HealType.Ally;
		healAmount = 6;
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 45;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.reuseDelay = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = SoundID.Item27;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CryrotherapyPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}
}
