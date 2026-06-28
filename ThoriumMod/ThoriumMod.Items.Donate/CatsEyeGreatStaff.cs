using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "CatsEye" })]
public class CatsEyeGreatStaff : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 110;
		((ModItem)this).Item.mana = 50;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
		((ModItem)this).Item.UseSound = SoundID.Item21;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CatsEyeGreatStaffCore>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 1; k++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<CatsEyeGreatStaffPro1>(), damage, 8f, ((Entity)player).whoAmI, (float)k, 0f, 0f);
		}
		for (int i = 0; i < 2; i++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<CatsEyeGreatStaffPro2>(), (int)((float)damage * 1.15f), knockback, ((Entity)player).whoAmI, (float)i, 0f, 0f);
		}
		for (int j = 0; j < 3; j++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<CatsEyeGreatStaffPro3>(), damage, knockback, ((Entity)player).whoAmI, (float)j, 0f, 0f);
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleCatsEyeGreatStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(495, 1);
		donatorRecipe.AddIngredient(3457, 10);
		donatorRecipe.AddIngredient(180, 5);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
