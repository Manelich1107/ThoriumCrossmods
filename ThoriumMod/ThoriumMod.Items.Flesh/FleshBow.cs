using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Flesh;

public class FleshBow : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 33;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().fleshRanged = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<UnfathomableFlesh>(), 9);
		obj.AddTile(134);
		obj.Register();
	}
}
