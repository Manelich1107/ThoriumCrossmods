using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

[LegacyName(new string[] { "OnyxGemsparkWall" })]
public class AquamarineGemsparkWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 92;
		((ModWall)this).AddMapEntry(new Color(0, 234, 234), (LocalizedText)null);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.3f;
		g = 0.5f;
		b = 0.5f;
	}
}
