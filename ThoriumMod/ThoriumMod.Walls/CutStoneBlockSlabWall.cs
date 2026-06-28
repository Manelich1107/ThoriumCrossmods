using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class CutStoneBlockSlabWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 4;
		((ModWall)this).AddMapEntry(new Color(140, 140, 140), (LocalizedText)null);
	}
}
