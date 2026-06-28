using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Walls;

public class PinkStainedGlass : ModWall
{
	public override void SetStaticDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Main.wallLight[((ModBlockType)this).Type] = true;
		Main.wallHouse[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 86;
		((ModBlockType)this).HitSound = SoundID.Shatter;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Color color = Lighting.GetColor((int)((float)i / 16f), (int)((float)j / 16f));
		r = (float)(int)((Color)(ref color)).R * 1f;
		g = (float)(int)((Color)(ref color)).G * 0.75f;
		b = (float)(int)((Color)(ref color)).B * 0.9f;
	}
}
