using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.DemonBlood;

public class DemonBloodPickAxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 32;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.tileBoost = 3;
		((ModItem)this).Item.pick = 200;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5.25f;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 16, 0);
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DemonBloodShard>(), 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
