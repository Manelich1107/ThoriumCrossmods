using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.EarlyMagic;

[LegacyName(new string[] { "Petrify" })]
public class Stun : ModItem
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
		((ModItem)this).Item.mana = 4;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 40);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = ThoriumSounds.BasicSpell;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StunPro>();
		((ModItem)this).Item.shootSpeed = 7f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Aquamarine>(), 1);
		obj.AddIngredient(75, 1);
		obj.AddTile(18);
		obj.Register();
	}
}
