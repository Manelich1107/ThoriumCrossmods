using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

[LegacyName(new string[] { "OnyxGemsparkWallOffline" })]
public class AquamarineGemsparkWallOffline : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 92;
		((ModWall)this).AddMapEntry(new Color(22, 133, 137), (LocalizedText)null);
	}
}
