using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class GlassPaneWall : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Main.wallHouse[((ModBlockType)this).Type] = true;
		Main.wallLight[((ModBlockType)this).Type] = true;
		Main.wallLargeFrames[((ModBlockType)this).Type] = 1;
		((ModBlockType)this).DustType = 13;
		((ModBlockType)this).HitSound = SoundID.Shatter;
	}
}
