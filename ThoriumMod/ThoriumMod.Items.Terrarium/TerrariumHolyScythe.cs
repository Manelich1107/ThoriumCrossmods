using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Terrarium;

public class TerrariumHolyScythe : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 70;
		((ModItem)this).Item.crit = 6;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 54;
		((ModItem)this).Item.value = Item.sellPrice(0, 13, 50, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TerrariumHolyScythePro>();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int orbType = ModContent.ProjectileType<TerrariumHolyScytheOrb>();
		for (int k = 0; k < 7; k++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f, 0f, orbType, (int)((float)damage * 0.5f), knockback, ((Entity)player).whoAmI, (float)k, 0f, 0f);
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 9);
		obj.AddTile(412);
		obj.Register();
	}
}
