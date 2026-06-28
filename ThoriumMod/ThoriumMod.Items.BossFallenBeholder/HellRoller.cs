using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.BossFallenBeholder;

public class HellRoller : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		isThrowerNon = true;
		((ModItem)this).Item.damage = 37;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HellRollerPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}
}
