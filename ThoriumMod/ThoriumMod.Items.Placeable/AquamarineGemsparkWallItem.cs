using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Walls;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "OnyxGemsparkWallItem" })]
public class AquamarineGemsparkWallItem : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 400;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<AquamarineGemsparkWall>());
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(4);
		obj.AddIngredient(ModContent.ItemType<AquamarineGemsparkBlock>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
