using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

public class Turntable : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<EmpowermentProlongation>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 105;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = ThoriumSounds.DubstepWub;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TurntablePro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0f, 4f);
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Bottom.Y + 10f, 5f, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Bottom.Y + 10f, -5f, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}
}
