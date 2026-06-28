using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class HorizontalCutGlassPaneWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLight[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 13;
		((ModBlockType)this).HitSound = SoundID.Shatter;
	}
}
