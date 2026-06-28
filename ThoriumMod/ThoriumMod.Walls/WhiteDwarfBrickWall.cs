using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class WhiteDwarfBrickWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 107;
		((ModWall)this).AddMapEntry(new Color(85, 170, 0), (LocalizedText)null);
	}
}
