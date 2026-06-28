using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class LeadColumn : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 82;
		Sets.IsBeam[((ModBlockType)this).Type] = true;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(19, 19, 19), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
