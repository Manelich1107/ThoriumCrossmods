using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

[LegacyName(new string[] { "OnyxWall" })]
public class AquamarineWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 1;
		Main.wallBlend[((ModBlockType)this).Type] = 1;
		((ModWall)this).AddMapEntry(new Color(52, 52, 52), (LocalizedText)null);
	}
}
