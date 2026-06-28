using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class MarineStalagmite3 : MarineStalagmite1
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Main.tileLighted[((ModBlockType)this).Type] = true;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.3f;
		g = 0.65f;
		b = 1.6f;
	}
}
