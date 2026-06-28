using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class DynastyWoodShojiWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 207;
		((ModWall)this).AddMapEntry(new Color(22, 78, 16), (LocalizedText)null);
	}
}
