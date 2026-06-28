using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GelGlove : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		isThrowerNon = true;
		((ModItem)this).Item.damage = 14;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(1);
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GelGlovePro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}
}
