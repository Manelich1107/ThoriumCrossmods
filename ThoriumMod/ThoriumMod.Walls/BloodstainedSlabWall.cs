using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class BloodstainedSlabWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLargeFrames[((ModBlockType)this).Type] = 1;
		((ModBlockType)this).DustType = 191;
		((ModWall)this).AddMapEntry(new Color(10, 10, 12), (LocalizedText)null);
	}
}
