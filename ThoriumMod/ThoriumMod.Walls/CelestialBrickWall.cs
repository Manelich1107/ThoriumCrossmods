using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class CelestialBrickWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 87;
		((ModWall)this).AddMapEntry(new Color(200, 160, 10), (LocalizedText)null);
	}
}
