using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Coral;

[LegacyName(new string[] { "OceanPickaxe" })]
public class CoralPickaxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 19;
		((ModItem)this).Item.damage = 6;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.pick = 50;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 19, 25);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().coralPickaxe = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(275, 7);
		obj.AddTile(16);
		obj.Register();
	}
}
