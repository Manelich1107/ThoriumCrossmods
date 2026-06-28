using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class SoulReaver : ThoriumItem
{
	public static readonly int HealAmount = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { HealAmount });

	public override void SetDefaults()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 72;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 54;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SoulReaverPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.reuseDelay = 10;
			((ModItem)this).Item.UseSound = SoundID.Item18;
		}
		else
		{
			((ModItem)this).Item.useStyle = 1;
			((ModItem)this).Item.reuseDelay = 0;
			((ModItem)this).Item.UseSound = SoundID.Item19;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.8f, ModContent.ProjectileType<SoulReaverPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<SoulReaverPro>(), (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSoulReaver, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(406, 1);
		donatorRecipe.AddIngredient(3261, 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<DarkMatter>(), 6);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSoulReaver, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(1200, 1);
		donatorRecipe2.AddIngredient(3261, 8);
		donatorRecipe2.AddIngredient(ModContent.ItemType<DarkMatter>(), 6);
		donatorRecipe2.AddTile(134);
		donatorRecipe2.Register();
	}
}
