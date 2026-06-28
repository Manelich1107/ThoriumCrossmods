using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "Chimes" })]
public class WindChimes : BardItem
{
	public int chimeAttack;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override bool PlayOnUse => false;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<MovementSpeed>(2);
		Empowerments.AddInfo<FlightTime>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 48;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.reuseDelay = 32;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = ThoriumSounds.WindChimes_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<WindChimesPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 20f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		chimeAttack++;
		if (chimeAttack >= 4)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<WindChimesPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			chimeAttack = 0;
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(751, 15);
		obj.AddIngredient(765, 15);
		obj.AddIngredient(575, 4);
		obj.AddTile(134);
		obj.Register();
	}
}
