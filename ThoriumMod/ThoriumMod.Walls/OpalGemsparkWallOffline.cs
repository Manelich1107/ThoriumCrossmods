using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class OpalGemsparkWallOffline : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 205;
		((ModWall)this).AddMapEntry(new Color(190, 155, 175), (LocalizedText)null);
	}
}
