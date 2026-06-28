using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "NorthLight" })]
public class NorthernLight : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 300;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.mana = 50;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 25, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(ModContent.RarityType<BloodOrangeRarity>());
		((ModItem)this).Item.UseSound = SoundID.Item88;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<NorthernLightPro0>();
		((ModItem)this).Item.shootSpeed = 1f;
		isCheat = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int north = ModContent.ProjectileType<NorthernLightPro0>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == north)
			{
				projectile.timeLeft = 10;
			}
		}
		Projectile.NewProjectile((IEntitySource)(object)source, Main.MouseWorld.X - 20f, Main.MouseWorld.Y - 20f, 0f, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleNorthernLight, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3570, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<InfernoEssence>(), 3);
		donatorRecipe.AddIngredient(ModContent.ItemType<DeathEssence>(), 3);
		donatorRecipe.AddIngredient(ModContent.ItemType<OceanEssence>(), 3);
		donatorRecipe.AddIngredient(3467, 20);
		donatorRecipe.AddIngredient(3459, 26);
		donatorRecipe.AddIngredient(3456, 26);
		donatorRecipe.AddIngredient(3457, 26);
		donatorRecipe.AddIngredient(3458, 26);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
