using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.EarlyMagic;

public class Dissolve : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 5;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 40);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = ThoriumSounds.BasicSpell;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DissolvePro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(999, 1);
		obj.AddIngredient(75, 1);
		obj.AddTile(18);
		obj.Register();
	}
}
