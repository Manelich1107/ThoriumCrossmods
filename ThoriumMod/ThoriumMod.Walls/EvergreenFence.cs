using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class EvergreenFence : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLight[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 93;
		((ModWall)this).AddMapEntry(new Color(50, 25, 0), (LocalizedText)null);
	}
}
