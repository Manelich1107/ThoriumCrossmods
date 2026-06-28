using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class YewWoodFence : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLight[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 155;
		((ModWall)this).AddMapEntry(new Color(100, 80, 50), (LocalizedText)null);
	}
}
