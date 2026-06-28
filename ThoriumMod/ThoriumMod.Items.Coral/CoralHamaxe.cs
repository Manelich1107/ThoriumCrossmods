using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Coral;

[LegacyName(new string[] { "OceanHamaxe" })]
public class CoralHamaxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 19;
		((ModItem)this).Item.useAnimation = 27;
		((ModItem)this).Item.damage = 6;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.axe = 11;
		((ModItem)this).Item.hammer = 45;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 4.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 19, 25);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(275, 7);
		obj.AddTile(16);
		obj.Register();
	}
}
