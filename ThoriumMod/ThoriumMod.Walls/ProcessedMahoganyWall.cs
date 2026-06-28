using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class ProcessedMahoganyWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 78;
		((ModWall)this).AddMapEntry(new Color(71, 42, 44), (LocalizedText)null);
	}
}
