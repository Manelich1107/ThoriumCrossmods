using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Icy;

public class IcyAxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.useTime = 19;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.damage = 6;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.axe = 9;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 4.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 25);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 7);
		obj.AddTile(18);
		obj.Register();
	}
}
