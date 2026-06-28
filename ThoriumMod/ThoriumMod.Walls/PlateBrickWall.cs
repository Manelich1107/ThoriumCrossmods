using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

[LegacyName(new string[] { "PlateWall" })]
public class PlateBrickWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 11;
		((ModWall)this).AddMapEntry(new Color(80, 80, 80), (LocalizedText)null);
	}
}
