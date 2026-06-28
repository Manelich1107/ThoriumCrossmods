using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Granite;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

public class GraniteBoomBox : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<EmpowermentProlongation>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 12;
		base.InspirationCost = 5;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = ThoriumSounds.BoomBox_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GraniteBoomBoxPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		bool any = false;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == type && projectile.ModProjectile is GraniteBoomBoxPro boomBox)
			{
				boomBox.Prolong();
				any = true;
			}
		}
		return !any;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GraniteEnergyCore>(), 8);
		obj.AddTile(16);
		obj.Register();
	}
}
