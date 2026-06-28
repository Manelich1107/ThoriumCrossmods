using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "OnyxTorch" })]
public class BlackTorch : TorchItemBase
{
	public override Vector3 TorchColor => new Vector3(0.3f, 0.25f, 0.5f);

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<global::ThoriumMod.Tiles.BlackTorch>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(3);
		obj.AddIngredient(8, 3);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Darksteel.SmoothCoal>(), 1);
		obj.Register();
	}
}
