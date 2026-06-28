using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class PotionShelfWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 7;
		((ModWall)this).AddMapEntry(new Color(152, 107, 72), (LocalizedText)null);
	}
}
