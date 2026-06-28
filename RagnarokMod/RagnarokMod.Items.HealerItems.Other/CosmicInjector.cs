using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Other;

public class CosmicInjector : ThoriumItem
{
	private int counter = 0;

	public override void SetDefaults()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 120;
		base.healType = (HealType)1;
		base.healAmount = 3;
		base.healDisplay = true;
		base.isHealer = true;
		((Entity)((ModItem)this).Item).width = 82;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 7;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		((ModItem)this).Item.UseSound = SoundID.Item17;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CosmicInjectorPro1>();
		((ModItem)this).Item.shootSpeed = 20f;
		((ModItem)this).Item.useAmmo = ModContent.ItemType<Syringe>();
	}

	public override bool CanConsumeAmmo(Item ammo, Player player)
	{
		if (Main.rand.Next(0, 100) < 80)
		{
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<CosmiliteBar>(), 8);
		recipe.AddIngredient(ModContent.ItemType<LethalInjection>(), 1);
		recipe.AddTile<CosmicAnvil>();
		recipe.Register();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (counter == 2)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<CosmicInjectorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			counter = 0;
		}
		else
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, ((ModItem)this).Item.shoot, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		counter++;
		float randAngle = Utils.NextFloat(Main.rand, 0.06f);
		Vector2 ccwVelocity = Utils.RotatedBy(velocity, (double)(0f - randAngle), default(Vector2));
		Vector2 cwVelocity = Utils.RotatedBy(velocity, (double)randAngle, default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position, ccwVelocity, ((ModItem)this).Item.shoot, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position, cwVelocity, ((ModItem)this).Item.shoot, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}
}
