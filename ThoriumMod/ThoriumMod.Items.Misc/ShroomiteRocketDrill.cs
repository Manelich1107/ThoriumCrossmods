using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Misc;

public class ShroomiteRocketDrill : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.IsDrill[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 34;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useTime = 3;
		((ModItem)this).Item.useAnimation = 25;
		((ModItem)this).Item.tileBoost = -1;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.pick = 200;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item23;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ShroomiteRocketDrillPro>();
		((ModItem)this).Item.shootSpeed = 40f;
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useTime = 30;
			((ModItem)this).Item.useAnimation = 30;
		}
		else
		{
			((ModItem)this).Item.useTime = 3;
			((ModItem)this).Item.useAnimation = 25;
			ThoriumGlobalItem.ApplyUseSpeedScalingForMechanicalTools(((ModItem)this).Item);
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<ShroomiteRocketDrillPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1552, 18);
		obj.AddTile(134);
		obj.Register();
	}
}
