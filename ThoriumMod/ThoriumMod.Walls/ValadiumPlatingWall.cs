using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class ValadiumPlatingWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLargeFrames[((ModBlockType)this).Type] = 1;
		((ModBlockType)this).DustType = 249;
		((ModWall)this).AddMapEntry(new Color(170, 60, 255), (LocalizedText)null);
	}
}
