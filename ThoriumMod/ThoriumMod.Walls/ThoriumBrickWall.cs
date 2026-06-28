using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

[LegacyName(new string[] { "ThoriumBrickBlockWall" })]
public class ThoriumBrickWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 15;
		((ModWall)this).AddMapEntry(new Color(150, 255, 255), (LocalizedText)null);
	}
}
