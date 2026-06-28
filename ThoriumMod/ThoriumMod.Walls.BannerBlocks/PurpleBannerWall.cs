using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls.BannerBlocks;

public class PurpleBannerWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = -1;
		((ModWall)this).AddMapEntry(new Color(67, 23, 87), (LocalizedText)null);
	}
}
