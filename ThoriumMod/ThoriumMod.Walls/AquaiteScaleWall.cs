using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

[LegacyName(new string[] { "SeaScaleWall" })]
public class AquaiteScaleWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 59;
		((ModWall)this).AddMapEntry(new Color(0, 120, 215), (LocalizedText)null);
	}
}
