using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Icy;

public class IcyPickaxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 19;
		((ModItem)this).Item.damage = 5;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.pick = 40;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 8);
		obj.AddTile(18);
		obj.Register();
	}
}
