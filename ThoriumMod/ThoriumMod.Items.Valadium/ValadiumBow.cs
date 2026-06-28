using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Valadium;

public class ValadiumBow : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 38;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().itemValadiumRanged = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ValadiumIngot>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
