using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "OnyxHook" })]
public class AquamarineHook : ModItem
{
	public override void SetDefaults()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.shootSpeed = 10.75f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AquamarineHookPro>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 0;
		((ModItem)this).Item.useAnimation = 0;
		((ModItem)this).Item.useTime = 0;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Aquamarine>(), 15);
		obj.AddTile(16);
		obj.Register();
	}
}
