using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class CursedWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 95;
		((ModWall)this).AddMapEntry(new Color(255, 225, 225), (LocalizedText)null);
	}
}
