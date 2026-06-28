using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

/// <summary>
/// Marine Kelp that is placed by the seeds
/// </summary>
public class MarineKelp2 : MarineKelp
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Main.tileCut[((ModBlockType)this).Type] = false;
	}
}
