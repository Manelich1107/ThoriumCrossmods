using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.SunkenSea;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Items.HealerItems.Other;

public class Prisma : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 8;
		base.isHealer = true;
		base.healDisplay = true;
		((Entity)((ModItem)this).Item).width = 48;
		((ModItem)this).Item.mana = 6;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityGreenBuyPrice;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PrismaPro1>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<PearlShard>(), 8);
		recipe.AddIngredient(ModContent.ItemType<SeaPrism>(), 10);
		recipe.AddIngredient(ModContent.ItemType<Navystone>(), 12);
		recipe.AddTile(16);
		recipe.Register();
	}
}
