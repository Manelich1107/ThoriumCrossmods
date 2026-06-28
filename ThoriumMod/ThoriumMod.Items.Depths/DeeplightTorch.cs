using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Depths;

[LegacyName(new string[] { "AnglerBulb" })]
public class DeeplightTorch : TorchItemBase
{
	public override Vector3 TorchColor => new Vector3(0.3f, 0.5f, 0.8f);

	public override bool IsWaterTorch => true;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.createTile = ModContent.TileType<global::ThoriumMod.Tiles.DeeplightTorch>();
	}
}
