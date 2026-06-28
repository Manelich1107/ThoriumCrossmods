using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class CutSandstoneBlockSlabWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 32;
		((ModWall)this).AddMapEntry(new Color(223, 220, 143), (LocalizedText)null);
	}
}
