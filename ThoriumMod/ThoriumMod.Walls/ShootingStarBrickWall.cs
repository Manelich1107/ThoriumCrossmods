using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class ShootingStarBrickWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 90;
		((ModWall)this).AddMapEntry(new Color(160, 0, 0), (LocalizedText)null);
	}
}
