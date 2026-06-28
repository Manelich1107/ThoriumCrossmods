using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dragon;

public class DragonsMallet : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 27;
		((ModItem)this).Item.damage = 26;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.hammer = 80;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 7.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GreenDragonScale>(), 12);
		obj.AddTile(134);
		obj.Register();
	}
}
