using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Other;

public class GraspofVoid : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 150;
		base.isHealer = true;
		base.healDisplay = true;
		base.radiantLifeCost = 4;
		((Entity)((ModItem)this).Item).width = 44;
		((ModItem)this).Item.mana = 12;
		((Entity)((ModItem)this).Item).height = 58;
		((ModItem)this).Item.scale = 1.2f;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<PureGreen>();
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GraspofVoidPro1>();
		((ModItem)this).Item.shootSpeed = 20f;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<RuinousSoul>(), 6);
		recipe.AddIngredient(ModContent.ItemType<DarkPlasma>(), 6);
		recipe.AddIngredient(ModContent.ItemType<PaganGrasp>(), 1);
		recipe.AddTile(412);
		recipe.Register();
	}
}
