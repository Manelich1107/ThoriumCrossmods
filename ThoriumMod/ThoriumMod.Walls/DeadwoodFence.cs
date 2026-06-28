using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class DeadwoodFence : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLight[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 22;
		((ModWall)this).AddMapEntry(new Color(95, 70, 50), (LocalizedText)null);
	}
}
