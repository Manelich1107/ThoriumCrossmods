using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class PollenPike : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.Spears[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 22;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 34;
		((ModItem)this).Item.useAnimation = 34;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PollenPikePro>();
		((ModItem)this).Item.shootSpeed = 9f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 0.8f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		float flux = Utils.NextFloat(Main.rand) * 42f * 0.75f * (float)((Entity)player).direction;
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.85f, type, 0, 0f, ((Entity)player).whoAmI, 0f, flux, 0f);
		int numberProjectiles = (player.strongBees ? 4 : 3);
		for (int i = 0; i < numberProjectiles; i++)
		{
			Vector2 perturbedSpeed = Utils.RotatedByRandom(new Vector2(velocity.X * 0.5f, velocity.Y * 0.5f), (double)MathHelper.ToRadians(30f));
			float scale = 1f - Utils.NextFloat(Main.rand) * 0.1f;
			perturbedSpeed *= scale;
			if (player.strongBees)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, ModContent.ProjectileType<BeeStrong>(), (int)((float)damage * 0.5f), 1f, ((Entity)player).whoAmI, 0f, 1f, 0f);
			}
			else
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, ModContent.ProjectileType<Bee>(), (int)((float)damage * 0.25f), 0f, ((Entity)player).whoAmI, 0f, 1f, 0f);
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePollenPike, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(2431, 16);
		donatorRecipe.AddIngredient(1125, 10);
		donatorRecipe.AddIngredient(209, 6);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
