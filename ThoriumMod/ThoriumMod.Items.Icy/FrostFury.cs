using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Icy;

public class FrostFury : ModItem
{
	public override void SetDefaults()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 8;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 25);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 6.6f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 7);
		obj.AddTile(18);
		obj.Register();
	}
}
