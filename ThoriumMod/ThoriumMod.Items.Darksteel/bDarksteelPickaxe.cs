using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Darksteel;

public class bDarksteelPickaxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.damage = 11;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.pick = 100;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 29, 75);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 7);
		obj.AddTile(16);
		obj.Register();
	}
}
