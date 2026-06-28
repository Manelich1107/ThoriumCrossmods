using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossThePrimordials;

public class Mjolnir : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 650;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.crit = 8;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 50, 0, 0);
		((ModItem)this).Item.rare = 9;
		((ModItem)this).Item.expert = true;
		((ModItem)this).Item.UseSound = SoundID.Item7;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MjolnirPro>();
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<TrueDamage>.Instance;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		int mjol3 = ModContent.ProjectileType<MjolnirPro3>();
		SoundEngine.PlaySound(ref SoundID.Item33, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == mjol3)
			{
				projectile.Kill();
			}
		}
		for (int index = 0; index < 12; index++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, mjol3, damage, knockback, ((Entity)player).whoAmI, (float)index, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<FamilyHeirloom>(), 1);
		obj.AddIngredient(ModContent.ItemType<DormantHammer>(), 1);
		obj.Register();
	}
}
