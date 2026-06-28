using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class MarineWall2 : AquaticDepthsWallBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 37;
		((ModWall)this).AddMapEntry(new Color(135, 170, 195), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
