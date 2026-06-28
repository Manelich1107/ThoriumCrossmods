using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.MagicItems;

[LegacyName(new string[] { "CycloneBook" })]
public class Cyclone : ModItem
{
	public override void SetDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 42;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.mana = 20;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CyclonePro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(531, 1);
		obj.AddIngredient(751, 20);
		obj.AddIngredient(575, 10);
		obj.AddTile(101);
		obj.Register();
	}
}
