using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class SpiritBreaker : ThoriumItem
{
	public static readonly int ArmorPenetration = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { ArmorPenetration });

	public override void SetStaticDefaults()
	{
		Sets.BonusAttackSpeedMultiplier[((ModItem)this).Item.type] = 0.1f;
	}

	public override void SetDefaults()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 31;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 68;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 18, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item74;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SpiritBreakerPro>();
		((ModItem)this).Item.shootSpeed = 8.6f;
		((ModItem)this).Item.useAmmo = AmmoID.Gel;
		((ModItem)this).Item.consumeAmmoOnFirstShotOnly = true;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSpiritBreaker, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(506, 1);
		donatorRecipe.AddIngredient(154, 25);
		donatorRecipe.AddIngredient(3261, 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
