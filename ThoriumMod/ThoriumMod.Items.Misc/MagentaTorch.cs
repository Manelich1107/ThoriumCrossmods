using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "OpalTorch" })]
public class MagentaTorch : TorchItemBase
{
	public override Vector3 TorchColor => new Vector3(0.9f, 0.1f, 0.6f);

	public override int HeldDustType => 205;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<global::ThoriumMod.Tiles.MagentaTorch>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(3);
		obj.AddIngredient(8, 3);
		obj.AddIngredient(ModContent.ItemType<Opal>(), 1);
		obj.Register();
	}
}
