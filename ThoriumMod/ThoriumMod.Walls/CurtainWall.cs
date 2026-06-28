using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class CurtainWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 1;
		((ModWall)this).AddMapEntry(new Color(180, 180, 180), (LocalizedText)null);
	}
}
