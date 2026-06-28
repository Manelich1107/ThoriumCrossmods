using MacroBardHealer.Projectiles;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MacroBardHealer.Items;

public class AsclepiteDrill : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 55;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.useTime = 2;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.UseSound = SoundID.Item23;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.pick = 235;
		((ModItem)this).Item.tileBoost = 3;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::MacroBardHealer.Projectiles.AsclepiteDrill>();
		((ModItem)this).Item.shootSpeed = 32f;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<AsclepiteBar>(12).AddTile(412)
			.Register();
	}
}
