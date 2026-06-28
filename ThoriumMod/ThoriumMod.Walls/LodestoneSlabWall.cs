using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class LodestoneSlabWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLargeFrames[((ModBlockType)this).Type] = 1;
		((ModBlockType)this).DustType = 9;
		((ModWall)this).AddMapEntry(new Color(160, 105, 85), (LocalizedText)null);
	}
}
