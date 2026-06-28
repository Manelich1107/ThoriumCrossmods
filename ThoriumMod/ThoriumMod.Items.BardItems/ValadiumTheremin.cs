using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Valadium;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

public class ValadiumTheremin : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<EmpowermentProlongation>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 42;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = ThoriumSounds.Theremin;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ValadiumThereminPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, 6f);
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		int offSet = ((((Entity)player).direction == 1) ? 12 : (-12));
		float waveDirection = ((((Entity)player).direction == 1) ? 1f : (-1f));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)offSet - 18f, position.Y - 2f, waveDirection, -4f, type, damage, knockback, ((Entity)player).whoAmI, 0f, waveDirection, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)offSet - 6f, position.Y - 2f, waveDirection, -4f, type, damage, knockback, ((Entity)player).whoAmI, 0f, waveDirection, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)offSet + 6f, position.Y - 2f, waveDirection, -4f, type, damage, knockback, ((Entity)player).whoAmI, 0f, waveDirection, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)offSet + 18f, position.Y - 2f, waveDirection, -4f, type, damage, knockback, ((Entity)player).whoAmI, 0f, waveDirection, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ValadiumIngot>(), 9);
		obj.AddTile(134);
		obj.Register();
	}
}
